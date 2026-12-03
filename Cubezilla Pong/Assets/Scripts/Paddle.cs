using UnityEngine;
using UnityEngine.UIElements;

public class Paddle : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 8.0f;
    [SerializeField] protected float topLimit = 5.5f;
    [SerializeField] protected float bottomLimit = -3.5f;

    protected void Move(float direction)
    {
        Vector3 position = transform.position;

        position.y += direction * moveSpeed * Time.deltaTime;

        position.y = Mathf.Clamp(position.y, bottomLimit, topLimit);

        transform.position = position;
        transform.position = position;

    }
}
