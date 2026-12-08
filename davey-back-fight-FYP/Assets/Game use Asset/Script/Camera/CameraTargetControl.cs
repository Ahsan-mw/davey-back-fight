using UnityEngine;

public class CameraTargetControl : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 5f;

    public Transform enemy;

    private void LateUpdate()
    {
        Vector3 desiredPosition = player.position;

        // If an enemy is selected
        if (enemy != null)
        {
            // Calculate midpoint between player and enemy
            desiredPosition = (player.position + enemy.position) / 2f;
        }

        
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    public void FocusEnemy(Target target)
    {
        enemy = target.transform;
    }

    public void UnlockEnemy()
    {
        enemy = null;
    }
}
