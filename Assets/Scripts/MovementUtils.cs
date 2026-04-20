using UnityEngine;

public static class MovementUtils
{
    public static void MoveToTarget(Transform transform, Vector3 targetPosition, float speed)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );
    }
}
