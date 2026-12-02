using NUnit.Framework.Constraints;
using UnityEngine;

public class Cubezilla : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float rotationSpeed = 90.0f;

    private Rigidbody cubezillaRb;

    public float MoveSpeed
    {
        get { return moveSpeed; }
        set
        {
            moveSpeed = Mathf.Clamp(value, 1.0f, 20.0f);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cubezillaRb = GetComponent<Rigidbody>();
        Launch();
    }

    // Update is called once per frame
    void Update()
    {
        Rotate();
    }

    private void Launch()
    {
        Vector3 direction = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), 0.0f).normalized;

        cubezillaRb.AddForce(direction * MoveSpeed, ForceMode.VelocityChange);
    }

    private void Rotate()
    {
        transform.Rotate(Vector3.one * rotationSpeed * Time.deltaTime);
    }
}
