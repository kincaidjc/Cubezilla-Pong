using UnityEngine;

public class Cubezilla : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip stateChangeSound;
    [SerializeField] private AudioClip purpleShotSound;
    [SerializeField] private float moveSpeed = 7.0f;
    [SerializeField] private float rotationSpeed = 90.0f;

    protected Rigidbody cubezillaRb;
    private Renderer cubeRenderer;
    private TrailRenderer cubeTrail;
    private Color originalColor;
    protected int colorIndex = -1;
    private Color[] colors =
    {
        Color.green, Color.yellow, Color.blue, Color.purple
    };
    private float[] stateSpeeds =
    {
        9.0f, 12.5f, 16.0f, 25.0f
    };
    public float MoveSpeed
    {
        get { return moveSpeed; }
        set
        {
            moveSpeed = Mathf.Clamp(value, 1.0f, 20.0f);
        }
    }

    protected virtual void Start()
    {
        cubezillaRb = GetComponent<Rigidbody>();
        cubeRenderer = GetComponent<Renderer>();
        cubeTrail = GetComponent<TrailRenderer>();
        audioSource = GetComponent<AudioSource>();

        cubeTrail.emitting = false;
        originalColor = cubeRenderer.material.color;
        Launch();
    }

    void Update()
    {
        Rotate();
    }

    protected virtual void Launch()
    {
        Vector3 direction = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), 0.0f).normalized;

        cubezillaRb.AddForce(direction * MoveSpeed, ForceMode.VelocityChange);
    }

    private void Rotate()
    {
        transform.Rotate(Vector3.one * rotationSpeed * Time.deltaTime);
    }

    protected void AdvanceCubeState()
    {

        colorIndex++;
        if (colorIndex >= colors.Length)
        {
            ResetState();
            return;
        }

        cubeRenderer.material.color = colors[colorIndex];
        SetSpeed(stateSpeeds[colorIndex]);

        if (colorIndex == colors.Length - 1)
        {
            cubeTrail.emitting = true;
        }
        else
        {
            cubeTrail.emitting = false;
        }
        PlayStateSound();
    }
    protected virtual void OnCollisionEnter(Collision collision)
    {
        AdvanceCubeState();
    }

    protected void ResetState()
    {
        colorIndex = -1;
        cubeRenderer.material.color = originalColor;
        SetSpeed(MoveSpeed);
        cubeTrail.emitting = false;
        cubeTrail.Clear();
        PlayStateSound();
    }

    protected void SetSpeed(float targetSpeed)
    {
        Vector3 direction = cubezillaRb.linearVelocity.normalized;

        cubezillaRb.linearVelocity = direction * targetSpeed;
    }

    protected void SetState(int newStateIndex)
    {
        colorIndex = newStateIndex;

        if (colorIndex == -1)
        {
            ResetState();
            return;
        }

        cubeRenderer.material.color = colors[colorIndex];
        SetSpeed(stateSpeeds[colorIndex]);

        if (colorIndex == colors.Length - 1)
        {
            cubeTrail.emitting = true;
        }
        else
        {
            cubeTrail.emitting = false;
            cubeTrail.Clear();
        }
        PlayStateSound();
    }

    protected void SetCubeColor(Color newColor)
    {
        cubeRenderer.material.color = newColor;
    }

    protected void ClearCubeTrail()
    {
        cubeTrail.emitting = false;
        cubeTrail.Clear();
    }

    protected void PlayStateSound()
    {
        if (colorIndex == -1)
        {
            audioSource.pitch = 0.85f;
            audioSource.PlayOneShot(stateChangeSound);
        }
        else if (colorIndex == 3)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(purpleShotSound);
        }
        else
        {
            audioSource.pitch = 1.0f + (colorIndex * 0.20f);
            audioSource.PlayOneShot(stateChangeSound);
        }
    }
    
}
