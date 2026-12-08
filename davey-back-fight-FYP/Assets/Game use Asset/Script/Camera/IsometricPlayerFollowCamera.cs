using UnityEngine;

public class IsometricPlayerFollowCamera : MonoBehaviour
{
    [SerializeField] Transform playerPosition;
    [SerializeField] float followSpeed = 1f;
    private Vector3 cameraVelocity = Vector3.zero;

    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        HandelCameraAction();

    }
    void HandelCameraAction()
    {

        Vector3 targetPosition = Vector3.SmoothDamp(transform.position, playerPosition.transform.position, ref cameraVelocity, followSpeed);
        transform.position = targetPosition;

    }
}
