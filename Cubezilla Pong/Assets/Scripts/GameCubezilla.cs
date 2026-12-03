using UnityEngine;

public class GameCubezilla : Cubezilla
{
    protected override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
    }

    protected override void Launch()
    {
        Vector3 direction = new Vector3(-1.0f, Random.Range(-0.6f, 0.6f), 0.0f).normalized;

        cubezillaRb.AddForce(direction * MoveSpeed, ForceMode.VelocityChange);
    }

    public void ResetRound()
    {
        cubezillaRb.linearVelocity = Vector3.zero;
        cubezillaRb.position = new Vector3(0.0f, 1.0f, -0.5f);

        ResetState();
        Launch();
    }
}
