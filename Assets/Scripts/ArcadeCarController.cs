using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArcadeCarController : MonoBehaviour
{
    [Header("Player")]
    public int playerIndex = 1;
    public string playerName = "Player 1";

    [Header("Movement")]
    public float acceleration = 28f;
    public float reverseSpeed = 14f;
    public float maxSpeed = 24f;
    public float steerStrength = 95f;
    public float grip = 6f;
    public float downForce = 55f;

    [Header("State")]
    public bool canControl = false;
    public float speedKmh;
    public bool isBoosting;
    public bool hasShield;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.35f;
    public LayerMask groundMask = ~0;
    public bool isGrounded;

    [Header("VFX Points")]
    public ParticleSystem boostFlames;
    public ParticleSystem driftSmoke;
    public ParticleSystem shieldAura;
    public TrailRenderer[] skidTrails;

    [Header("Audio")]
    public AudioSource engineSource;
    public AudioSource sfxSource;
    public AudioClip engineClip;
    public AudioClip pickupClip;
    public AudioClip collisionClip;

    private Rigidbody rb;
    private float boostTimer;
    private float slowTimer;
    private float shieldTimer;
    private float currentMaxSpeed;
    private float currentAccel;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 0.2f;
        rb.angularDamping = 2.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.None;
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Smooth collider to avoid snagging on tile seams
        var col = GetComponent<Collider>();
        if (col != null)
        {
            var mat = new PhysicsMaterial("CarMat");
            mat.dynamicFriction = 0.2f;
            mat.staticFriction = 0.2f;
            mat.frictionCombine = PhysicsMaterialCombine.Minimum;
            mat.bounciness = 0f;
            mat.bounceCombine = PhysicsMaterialCombine.Minimum;
            col.material = mat;
        }

        currentMaxSpeed = maxSpeed;
        currentAccel = acceleration;
    }

    void Update()
    {
        UpdateTimers();
        UpdateAudio();
        UpdateVfx();
    }

    void FixedUpdate()
    {
        CheckGrounded();
        if (!canControl)
        {
            ApplyGrip();
            ApplyDownForce();
            speedKmh = rb.linearVelocity.magnitude * 3.6f;
            return;
        }

        float throttle = RaceInput.Throttle(playerIndex);
        float steer = RaceInput.Steer(playerIndex);

        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        float forwardSpeed = localVel.z;

        float targetMax = currentMaxSpeed;
        if (throttle > 0.1f)
        {
            if (forwardSpeed < targetMax)
                rb.AddForce(transform.forward * throttle * currentAccel, ForceMode.Acceleration);
        }
        else if (throttle < -0.1f)
        {
            if (forwardSpeed > -reverseSpeed)
                rb.AddForce(transform.forward * throttle * currentAccel * 0.8f, ForceMode.Acceleration);
        }
        else
        {
            rb.AddForce(-transform.forward * forwardSpeed * 0.5f, ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(rb.linearVelocity.magnitude / 3f);
        float steerAmount = steer * steerStrength * speedFactor * Time.fixedDeltaTime;
        if (Mathf.Abs(forwardSpeed) > 0.5f)
        {
            float direction = forwardSpeed >= 0 ? 1f : -1f;
            Quaternion turn = Quaternion.Euler(0f, steerAmount * direction, 0f);
            rb.MoveRotation(rb.rotation * turn);
        }

        ApplyGrip();
        ApplyDownForce();
        LimitSpeed();

        speedKmh = rb.linearVelocity.magnitude * 3.6f;
    }

    void CheckGrounded()
    {
        Vector3 origin = groundCheck != null ? groundCheck.position : transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckRadius + 0.2f, groundMask, QueryTriggerInteraction.Ignore);
    }

    void ApplyGrip()
    {
        if (!isGrounded) return;
        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        float sideways = localVel.x;
        float gripStrength = isBoosting ? grip * 0.7f : grip;
        Vector3 counter = -transform.right * sideways * gripStrength;
        rb.AddForce(counter, ForceMode.Acceleration);
    }

    void ApplyDownForce()
    {
        if (!isGrounded)
        {
            // stronger gravity feel when airborne to prevent flying
            rb.AddForce(Vector3.down * downForce * 1.5f, ForceMode.Acceleration);
            return;
        }
        rb.AddForce(-transform.up * downForce * rb.linearVelocity.magnitude, ForceMode.Force);
    }

    void LimitSpeed()
    {
        Vector3 flat = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float max = currentMaxSpeed;
        if (flat.magnitude > max)
        {
            Vector3 limited = flat.normalized * max;
            rb.linearVelocity = new Vector3(limited.x, rb.linearVelocity.y, limited.z);
        }
    }

    void UpdateTimers()
    {
        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f)
            {
                isBoosting = false;
                currentMaxSpeed = maxSpeed;
                currentAccel = acceleration;
                if (slowTimer > 0f) ApplySlowState();
            }
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f && !isBoosting)
            {
                currentMaxSpeed = maxSpeed;
                currentAccel = acceleration;
            }
        }

        if (shieldTimer > 0f)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f)
            {
                hasShield = false;
            }
        }
    }

    void ApplySlowState()
    {
        currentMaxSpeed = maxSpeed * 0.55f;
        currentAccel = acceleration * 0.6f;
    }

    public void ApplyBoost(float duration, float speedMultiplier, float accelMultiplier)
    {
        boostTimer = duration;
        isBoosting = true;
        slowTimer = 0f;
        currentMaxSpeed = maxSpeed * speedMultiplier;
        currentAccel = acceleration * accelMultiplier;
        rb.AddForce(transform.forward * 10f, ForceMode.VelocityChange);
        if (sfxSource != null && pickupClip != null) sfxSource.PlayOneShot(pickupClip);
    }

    public void ApplySlow(float duration)
    {
        if (hasShield)
        {
            ConsumeShield();
            return;
        }
        if (isBoosting) return;
        slowTimer = duration;
        ApplySlowState();
        if (sfxSource != null && collisionClip != null) sfxSource.PlayOneShot(collisionClip, 0.6f);
    }

    public void ApplyShield(float duration)
    {
        hasShield = true;
        shieldTimer = duration;
        if (sfxSource != null && pickupClip != null) sfxSource.PlayOneShot(pickupClip);
    }

    public void ApplyJumpPad(float upwardForce, float forwardForce)
    {
        // Gentle bump only (keeps car grounded-feeling)
        Vector3 vel = rb.linearVelocity;
        if (vel.y > 2f) vel.y = 2f;
        rb.linearVelocity = vel;
        rb.AddForce(Vector3.up * Mathf.Min(upwardForce, 4f) + transform.forward * Mathf.Min(forwardForce, 2f), ForceMode.VelocityChange);
        if (sfxSource != null && pickupClip != null) sfxSource.PlayOneShot(pickupClip, 0.5f);
    }

    public void ConsumeShield()
    {
        hasShield = false;
        shieldTimer = 0f;
        if (shieldAura != null) shieldAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void ResetMotion()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void UpdateAudio()
    {
        if (engineSource == null || engineClip == null) return;
        if (!engineSource.isPlaying)
        {
            engineSource.clip = engineClip;
            engineSource.loop = true;
            engineSource.Play();
        }
        float speed = rb.linearVelocity.magnitude;
        engineSource.pitch = Mathf.Lerp(0.8f, 1.8f, Mathf.Clamp01(speed / maxSpeed));
        engineSource.volume = canControl ? Mathf.Lerp(0.2f, 0.7f, Mathf.Clamp01(speed / maxSpeed)) : 0.15f;
    }

    void UpdateVfx()
    {
        if (boostFlames != null)
        {
            if (isBoosting && !boostFlames.isPlaying) boostFlames.Play();
            if (!isBoosting && boostFlames.isPlaying) boostFlames.Stop();
        }
        if (shieldAura != null)
        {
            if (hasShield && !shieldAura.isPlaying) shieldAura.Play();
            if (!hasShield && shieldAura.isPlaying) shieldAura.Stop();
        }

        bool drifting = isGrounded && canControl && rb.linearVelocity.magnitude > 6f && Mathf.Abs(RaceInput.Steer(playerIndex)) > 0.5f;
        if (driftSmoke != null)
        {
            if (drifting && !driftSmoke.isPlaying) driftSmoke.Play();
            if (!drifting && driftSmoke.isPlaying) driftSmoke.Stop();
        }
        if (skidTrails != null)
        {
            foreach (var t in skidTrails)
            {
                if (t != null) t.emitting = drifting;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision == null) return;
        float impact = collision.relativeVelocity.magnitude;
        if (impact > 4f && sfxSource != null && collisionClip != null)
        {
            sfxSource.PlayOneShot(collisionClip, Mathf.Clamp01(impact / 20f));
        }
    }
}
