using UnityEngine;

public class Paddle : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 10.0f;
    [SerializeField] protected float topLimit = 5.5f;
    [SerializeField] protected float bottomLimit = -3.5f;
    protected bool canMove = true;

    protected void Move(float direction)
    {
        if (!canMove)
        {
            return;
        }

        Vector3 position = transform.position;

        position.y += direction * moveSpeed * Time.deltaTime;

        position.y = Mathf.Clamp(position.y, bottomLimit, topLimit);

        transform.position = position;
        transform.position = position;

    }

    public void StopMovement()
    {
        canMove = false;
    }
}
