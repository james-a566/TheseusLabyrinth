using System.Collections.Generic;
using UnityEngine;

public class ThreadManager : MonoBehaviour
{
    public static ThreadManager I { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject threadNodePrefab;
    [SerializeField] private GameObject threadEdgePrefab;

    [SerializeField] private float anchorCost = 2f; // cost to start a new disconnected fragment


    [Header("Spool")]
    [SerializeField] private float spoolMax = 40f;
    [SerializeField] private float spoolCurrent = 40f;
    [SerializeField] private float costPerUnit = 1f;

    [Header("Placement")]
    [SerializeField] private float snapRadius = 1.25f;
    [SerializeField] private int maxNodesPerRoom = 200;
    [SerializeField] private float edgeGraceTime = 1.0f;


    // --- Data (per room) ---
    private readonly Dictionary<string, List<Vector3>> nodesByRoom = new();

    private readonly Dictionary<string, List<(int a, int b, float placedTime)>> edgesByRoom = new();

    // --- Runtime spawned (current room only) ---
    private readonly List<GameObject> spawnedNodes = new();
    private readonly List<GameObject> spawnedEdges = new();

    // For reclaim: stack of placed edges in the current room (node index pairs)
    private readonly Dictionary<string, Stack<(int a, int b, float cost)>> edgeStackByRoom = new();

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    public float SpoolCurrent => spoolCurrent;
    public float SpoolMax => spoolMax;

    public void AddSpoolMax(float amount, bool refillToMax = true)
    {
        spoolMax = Mathf.Max(0, spoolMax + amount);
        if (refillToMax) spoolCurrent = spoolMax;
        else spoolCurrent = Mathf.Min(spoolCurrent, spoolMax);
    }

    /// <summary>
    /// Place first anchor OR extend from nearest node within snapRadius.
    /// </summary>
    public bool TryPlaceOrExtend(string roomId, Vector3 worldPos)
    {
        if (string.IsNullOrWhiteSpace(roomId))
            return false;

        if (!nodesByRoom.TryGetValue(roomId, out var nodes))
        {
            nodes = new List<Vector3>();
            nodesByRoom[roomId] = nodes;
        }

        if (nodes.Count >= maxNodesPerRoom)
            return false;

        // FIRST NODE: allowed anywhere, no snap required, no edge created
        if (nodes.Count == 0)
        {
            nodes.Add(worldPos);
            SpawnForRoom(roomId); // refresh visuals for this room
            return true;
        }

        // Find nearest existing node to snap from
        int nearest = FindNearestNodeIndex(nodes, worldPos, snapRadius);
        if (nearest < 0)
        {
            // Always allow a disconnected node
            if (spoolCurrent >= anchorCost)
                spoolCurrent -= anchorCost;

            nodes.Add(worldPos);
            SpawnForRoom(roomId);
            return true;
        }


        float dist = Vector3.Distance(nodes[nearest], worldPos);
        float cost = dist * costPerUnit;
        if (spoolCurrent < cost)
            return false;

        // Spend spool, add node, add edge
        spoolCurrent -= cost;

        int newIndex = nodes.Count;
        nodes.Add(worldPos);

        if (!edgesByRoom.TryGetValue(roomId, out var edges))
{
    edges = new List<(int a, int b, float placedTime)>();
    edgesByRoom[roomId] = edges;
}

        edges.Add((nearest, newIndex, Time.time));

        if (!edgeStackByRoom.TryGetValue(roomId, out var stack))
        {
            stack = new Stack<(int a, int b, float cost)>();
            edgeStackByRoom[roomId] = stack;
        }
        stack.Push((nearest, newIndex, cost));

        SpawnForRoom(roomId); // refresh visuals
        return true;
    }

    public bool TryReclaimLast(string roomId)
    {
        if (string.IsNullOrWhiteSpace(roomId))
            return false;

        if (!nodesByRoom.TryGetValue(roomId, out var nodes) || nodes.Count == 0)
            return false;

        // If only one node exists, reclaiming removes it (your call: allow or not)
        if (nodes.Count == 1)
        {
            nodes.Clear();
            // clear edges too
            if (edgesByRoom.ContainsKey(roomId)) edgesByRoom[roomId].Clear();
            if (edgeStackByRoom.ContainsKey(roomId)) edgeStackByRoom[roomId].Clear();
            SpawnForRoom(roomId);
            return true;
        }

        if (!edgeStackByRoom.TryGetValue(roomId, out var stack) || stack.Count == 0)
            return false;

        var last = stack.Pop();

        // Refund spool
        spoolCurrent = Mathf.Min(spoolMax, spoolCurrent + last.cost);

        // Remove the newest node (assumes we only reclaim the most recent extension)
        int lastNodeIndex = nodes.Count - 1;
        if (last.b != lastNodeIndex)
        {
            // If you later allow branching, this becomes more complex.
            // For now, we enforce LIFO extension, so this should always match.
            return false;
        }

        nodes.RemoveAt(lastNodeIndex);

        // Remove last edge from edges list (it should be the last edge too)
        if (edgesByRoom.TryGetValue(roomId, out var edges) && edges.Count > 0)
            edges.RemoveAt(edges.Count - 1);

        SpawnForRoom(roomId);
        return true;
    }

    public void SpawnForRoom(string roomId)
    {
        ClearSpawned();

        if (string.IsNullOrWhiteSpace(roomId)) return;

        nodesByRoom.TryGetValue(roomId, out var nodes);
        edgesByRoom.TryGetValue(roomId, out var edges);

        if (nodes != null)
        {
            for (int i = 0; i < nodes.Count; i++)
                spawnedNodes.Add(Instantiate(threadNodePrefab, nodes[i], Quaternion.identity));
        }

        if (edges != null && nodes != null)
        {
            for (int i = 0; i < edges.Count; i++)
            {
                var e = edges[i];
                int a = e.Item1;
                int b = e.Item2;
                SpawnEdge(nodes[a], nodes[b]);
            }
        }
    }

    private void SpawnEdge(Vector3 a, Vector3 b)
    {
        if (threadEdgePrefab == null) return;

        var go = Instantiate(threadEdgePrefab, Vector3.zero, Quaternion.identity);
        var lr = go.GetComponent<LineRenderer>();
        if (lr != null)
        {
            lr.positionCount = 2;
            lr.SetPosition(0, a);
            lr.SetPosition(1, b);
        }
        spawnedEdges.Add(go);
    }

    private int FindNearestNodeIndex(List<Vector3> nodes, Vector3 pos, float radius)
    {
        float r2 = radius * radius;
        int best = -1;
        float bestD2 = float.MaxValue;

        for (int i = 0; i < nodes.Count; i++)
        {
            float d2 = (nodes[i] - pos).sqrMagnitude;
            if (d2 <= r2 && d2 < bestD2)
            {
                bestD2 = d2;
                best = i;
            }
        }

        return best;
    }

    private void ClearSpawned()
    {
        for (int i = 0; i < spawnedNodes.Count; i++) if (spawnedNodes[i]) Destroy(spawnedNodes[i]);
        for (int i = 0; i < spawnedEdges.Count; i++) if (spawnedEdges[i]) Destroy(spawnedEdges[i]);
        spawnedNodes.Clear();
        spawnedEdges.Clear();
    }

    private static float DistancePointToSegmentSqr(Vector3 p, Vector3 a, Vector3 b)
{
    Vector3 ab = b - a;
    Vector3 ap = p - a;

    float abLen2 = Vector3.SqrMagnitude(ab);
    if (abLen2 < 0.000001f)
        return Vector3.SqrMagnitude(p - a);

    float t = Vector3.Dot(ap, ab) / abLen2;
    t = Mathf.Clamp01(t);

    Vector3 closest = a + ab * t;
    return Vector3.SqrMagnitude(p - closest);
}
    public bool SeverNearestEdge(string roomId, Vector3 worldPos, float radius)
{
    if (string.IsNullOrWhiteSpace(roomId)) return false;

    if (!nodesByRoom.TryGetValue(roomId, out var nodes) || nodes == null || nodes.Count < 2)
        return false;

    if (!edgesByRoom.TryGetValue(roomId, out var edges) || edges == null || edges.Count == 0)
        return false;

    float r2 = radius * radius;

    int bestEdgeIndex = -1;
    float bestD2 = float.MaxValue;

    for (int i = 0; i < edges.Count; i++)
    {
        var edge = edges[i];
        int a = edge.Item1;
        int b = edge.Item2;
        float placedTime = edge.Item3;

        // Skip edges that are still in grace period
        if (Time.time - placedTime < edgeGraceTime)
            continue;

        if (a < 0 || a >= nodes.Count || b < 0 || b >= nodes.Count)
            continue;

        Vector3 p0 = nodes[a];
        Vector3 p1 = nodes[b];

        float d2 = DistancePointToSegmentSqr(worldPos, p0, p1);
        if (d2 <= r2 && d2 < bestD2)
        {
            bestD2 = d2;
            bestEdgeIndex = i;
        }
    }

    if (bestEdgeIndex < 0)
        return false;

    // Remove the edge (nodes remain)
    var removed = edges[bestEdgeIndex];
    edges.RemoveAt(bestEdgeIndex);

    int ra = removed.Item1;
    int rb = removed.Item2;

    // Rebuild reclaim stack so it doesn't reference a severed edge
    if (edgeStackByRoom.TryGetValue(roomId, out var stack) && stack.Count > 0)
    {
        var temp = new List<(int a, int b, float cost)>(stack.Count);
        while (stack.Count > 0) temp.Add(stack.Pop());

        for (int i = temp.Count - 1; i >= 0; i--)
        {
            var e = temp[i];
            bool same = (e.a == ra && e.b == rb) || (e.a == rb && e.b == ra);
            if (!same) stack.Push(e);
        }
    }

    SpawnForRoom(roomId);
    return true;
}




}
