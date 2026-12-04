using UnityEngine;

public class GameCubezilla : Cubezilla
{
    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            HandlePaddleCollision();
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            HandleWallCollision(collision);
        }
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

    private void HandlePaddleCollision()
    {
        AdvanceCubeState();
    }

    private void HandleWallCollision(Collision collision)
    {
        WallState wall = collision.gameObject.GetComponent<WallState>();

        if (wall == null)
        {
            return;
        }

        int cubeState = colorIndex;
        int wallState = wall.StateIndex;

        SetState(wallState);
        wall.SetState(cubeState);
    }


}
