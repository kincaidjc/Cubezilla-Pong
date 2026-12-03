using UnityEngine;

public class AiPaddle : Paddle
{
    [SerializeField] private Transform cubezilla;
    [SerializeField] private float deadZone = 0.15f;
     void Update()
    {
        float difference = cubezilla.position.y - transform.position.y;

        if (Mathf.Abs(difference) > deadZone)
        {
            Move(Mathf.Sign(difference));
        }
    }
}
