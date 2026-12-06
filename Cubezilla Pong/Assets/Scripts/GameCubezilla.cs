using UnityEngine;

public class GameCubezilla : Cubezilla
{
    private GameObject currentContact;
    private bool powerShotActive = false;
    private Color powerShotColor = Color.red;
    private AudioSource audioSource;

    [SerializeField] private AudioClip powerShotSound;
    [SerializeField] private AudioClip blockedShotSound;
    [SerializeField] private float powerShotSpeed = 50.0f;
    [SerializeField] private TrailRenderer orangeTrail;
    [SerializeField] private TrailRenderer redTrail;
    [SerializeField] private TrailRenderer blueTrail;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ParticleSystem blockedEffect;
    public int ScoreValue
    {
        get
        {
            if (powerShotActive)
            {
                return 3;
            }
            return 1;
        }
    }

    protected override void Start()
    {
        base.Start();

        audioSource = GetComponent<AudioSource>();

        SetPowerShotTrails(false);
    }
    
    
    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == currentContact)
        {
            return;
        }

        currentContact = collision.gameObject;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            HandlePaddleCollision(collision);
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

        powerShotActive = false;
        SetPowerShotTrails(false);
        ResetState();
        Launch();
    }

    private void HandlePaddleCollision(Collision collision)
    {
        

        if (powerShotActive)
        {
            if (collision.gameObject.GetComponent<PlayerPaddle>() != null)
            {
                gameManager.AddPlayerBlockPoint();
            }
            else if (collision.gameObject.GetComponent<AiPaddle>() != null)
            {
                gameManager.AddAiBlockPoint();
                
            }

            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(blockedShotSound);

            ContactPoint contact = collision.GetContact(0);

            blockedEffect.transform.position = contact.point;
            blockedEffect.Clear();
            blockedEffect.Play();


            powerShotActive = false;
            SetPowerShotTrails(false);
            ResetState();
            return;
        }

        if (colorIndex == 3)
        {
            ActivatePowerShot(collision);
            return;
        }

        AdvanceCubeState();

    }

    private void HandleWallCollision(Collision collision)
    {
        if (powerShotActive)
        {
            return;
        }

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

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == currentContact)

            currentContact = null;
    }

    private void SetPowerShotAppearance()
    {
        ClearCubeTrail();
        SetCubeColor(powerShotColor);
        SetPowerShotTrails(true);
    }

    private void ActivatePowerShot(Collision collision)
    {
        powerShotActive = true;
        SetPowerShotAppearance();

        audioSource.pitch = 1.0f;
        audioSource.PlayOneShot(powerShotSound);

        Vector3 direction = cubezillaRb.linearVelocity.normalized;

        if (collision.gameObject.GetComponent<PlayerPaddle>() != null)
        {
            direction.x = -Mathf.Abs(direction.x);
        }
        else if (collision.gameObject.GetComponent<AiPaddle>() != null)
        {
            direction.x = Mathf.Abs(direction.x);
        }

        cubezillaRb.linearVelocity = direction.normalized * powerShotSpeed;
    }

    private void SetPowerShotTrails(bool active)
    {
        orangeTrail.emitting = active;
        redTrail.emitting = active;
        blueTrail.emitting = active;

        if (!active)
        {
            orangeTrail.Clear();
            redTrail.Clear();
            blueTrail.Clear();
        }
    }

}
