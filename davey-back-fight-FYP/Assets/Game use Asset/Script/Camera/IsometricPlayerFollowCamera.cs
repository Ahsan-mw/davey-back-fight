using UnityEngine;

public class IsometricPlayerFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset;
    

    public Transform currentTarget;

    private void LateUpdate()
    {
        Vector3 targetPosition = currentTarget != null
            ? currentTarget.position
            : player.position;

        Vector3 desiredPosition = targetPosition + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    public void FocusTarget(Target target)
    {
        currentTarget = target.transform;
    }

    public void ResetFocus()
    {
        currentTarget = null;
    }
}