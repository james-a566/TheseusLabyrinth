using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [SerializeField] private Vector2 offset;
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Axis Locks")]
    [SerializeField] private bool lockX = false;
    [SerializeField] private bool lockY = false;

    private Vector3 velocity;

    public void SnapToTarget()
{
    if (target == null) return;

    Vector3 targetPos = target.position;
    Vector3 snapped = new Vector3(
        lockX ? transform.position.x : targetPos.x + offset.x,
        lockY ? transform.position.y : targetPos.y + offset.y,
        transform.position.z
    );

    transform.position = snapped;
    velocity = Vector3.zero; // cancel SmoothDamp momentum
}

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position;
        Vector3 desired = new Vector3(
            lockX ? transform.position.x : targetPos.x + offset.x,
            lockY ? transform.position.y : targetPos.y + offset.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired,
            ref velocity,
            smoothTime
        );
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
