using UnityEngine;

public enum InteractableType
{
    NitroPickup,
    ShieldPickup,
    BoostPad,
    JumpPad,
    SlowHazard
}

public class TrackInteractable : MonoBehaviour
{
    public InteractableType type = InteractableType.NitroPickup;
    public float boostDuration = 2.0f;
    public float boostSpeedMultiplier = 1.5f;
    public float boostAccelMultiplier = 1.4f;
    public float shieldDuration = 5f;
    public float slowDuration = 2f;
    public float jumpUpForce = 3f;
    public float jumpForwardForce = 1.5f;
    public float respawnDelay = 3f;

    public GameObject visualRoot;
    public ParticleSystem pickupVfx;

    private Collider col;
    private float hiddenUntil = 0f;

    void Awake()
    {
        col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        if (visualRoot != null && hiddenUntil > 0f && Time.time >= hiddenUntil)
        {
            visualRoot.SetActive(true);
            if (col != null) col.enabled = true;
            hiddenUntil = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var car = other.GetComponentInParent<ArcadeCarController>();
        if (car == null) return;

        switch (type)
        {
            case InteractableType.NitroPickup:
                car.ApplyBoost(boostDuration, boostSpeedMultiplier, boostAccelMultiplier);
                Consume();
                break;
            case InteractableType.ShieldPickup:
                car.ApplyShield(shieldDuration);
                Consume();
                break;
            case InteractableType.BoostPad:
                car.ApplyBoost(1.2f, 1.35f, 1.3f);
                PlayVfx();
                break;
            case InteractableType.JumpPad:
                car.ApplyJumpPad(jumpUpForce, jumpForwardForce);
                PlayVfx();
                break;
            case InteractableType.SlowHazard:
                car.ApplySlow(slowDuration);
                PlayVfx();
                break;
        }
    }

    void Consume()
    {
        PlayVfx();
        if (respawnDelay > 0f)
        {
            if (visualRoot != null) visualRoot.SetActive(false);
            else gameObject.SetActive(false);
            if (col != null) col.enabled = false;
            hiddenUntil = Time.time + respawnDelay;
            if (visualRoot == null) Invoke(nameof(Reenable), respawnDelay);
        }
    }

    void Reenable()
    {
        gameObject.SetActive(true);
        if (col != null) col.enabled = true;
    }

    void PlayVfx()
    {
        if (pickupVfx != null) pickupVfx.Play();
    }
}
