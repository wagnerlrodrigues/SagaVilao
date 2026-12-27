using UnityEngine;

/// <summary>E - Buff: 2x de dano dos ataques basicos por 10s.</summary>
public class BuffSkill : MonoBehaviour
{
    public KeyCode Key = KeyCode.E;
    public float Duration = 10f;
    public float Cooldown = 20f;
    public float Multiplier = 2f;

    public bool IsActive { get { return activeTimer > 0f; } }
    public float CooldownRemaining { get { return Mathf.Max(0f, cooldownTimer); } }
    public float ActiveRemaining { get { return Mathf.Max(0f, activeTimer); } }

    float activeTimer;
    float cooldownTimer;
    float pulseTimer;

    void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        bool locked = VillainController.Instance != null && VillainController.Instance.ControlLocked;
        if (!locked && !IsActive && cooldownTimer <= 0f && Input.GetKeyDown(Key))
        {
            SagaProgress.NoteBuff();
            activeTimer = Duration;
            SimpleVFX.SpawnRing(transform.position,
                new Color(1f, 0.62f, 0.25f, 0.9f), 2.6f, 0.5f);
            SimpleVFX.Burst(transform.position + Vector3.up * 1.6f,
                new Color(1f, 0.7f, 0.3f), 20);
            cooldownTimer = Cooldown;
            if (VillainCombat.Instance != null)
                VillainCombat.Instance.DamageMultiplier = Multiplier;
            SimpleVFX.SpawnDisc(transform.position, 1.2f, new Color(1f, 0.55f, 0.2f, 0.8f), 0.5f);
        }

        if (!IsActive) return;
        activeTimer -= Time.deltaTime;
        pulseTimer -= Time.deltaTime;
        if (pulseTimer <= 0f)
        {
            pulseTimer = 0.6f;
            SimpleVFX.SpawnDisc(transform.position, 0.9f, new Color(1f, 0.55f, 0.2f, 0.45f), 0.45f);
        }
        if (activeTimer <= 0f && VillainCombat.Instance != null)
            VillainCombat.Instance.DamageMultiplier = 1f;
    }
}
