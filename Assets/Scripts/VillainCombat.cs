using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Combate do Vilao: combo de 4 golpes (LMB), pesado direto (RMB),
/// recurso Tinta (aprovado: enche acertando golpes, alimenta o R).
/// Numeros iniciais = tabela proposta do GDD v1.1, editaveis no Inspector.
/// </summary>
public class VillainCombat : MonoBehaviour
{
    public static VillainCombat Instance { get; private set; }

    [Serializable]
    public class ComboHit
    {
        public string Name;
        public float Damage;
        public float Range;
        public float Angle;
        public float Duration;
        public float KnockForce;
        public float LungeSpeed;
    }

    [Header("Combo (LMB) - valores propostos do GDD")]
    public List<ComboHit> Combo = new List<ComboHit>
    {
        new ComboHit { Name = "Lua esq->dir",  Damage = 10f, Range = 2.2f, Angle = 90f, Duration = 0.32f, KnockForce = 2f },
        new ComboHit { Name = "Lua dir->esq",  Damage = 10f, Range = 2.2f, Angle = 90f, Duration = 0.32f, KnockForce = 2f },
        new ComboHit { Name = "Lua vertical",  Damage = 13f, Range = 2.3f, Angle = 80f, Duration = 0.38f, KnockForce = 3f },
        new ComboHit { Name = "Pesado investida", Damage = 20f, Range = 2.4f, Angle = 90f, Duration = 0.55f, KnockForce = 7f, LungeSpeed = 7f },
    };
    public float ComboWindow = 0.9f;

    [Header("Pesado (RMB)")]
    public float HeavyDamage = 18f;
    public float HeavyRange = 2.4f;
    public float HeavyAngle = 70f;
    public float HeavyDuration = 0.6f;

    [Header("Modo a distancia (especial R)")]
    public bool RangedMode;
    public float RangedDamage = 12f;
    public float RangedRange = 7f;
    public float RangedAngle = 60f;

    [Header("Tinta")]
    public float MaxTinta = 100f;
    public float Tinta { get; private set; }

    /// <summary>Multiplicador do buff (E). 1 = normal, 2 = buff ativo.</summary>
    public float DamageMultiplier = 1f;
    public int NextComboIndex { get { return comboIndex; } }
    public bool IsAttacking { get { return attackTimer > 0f; } }

    int comboIndex;
    float comboResetTimer;
    float attackTimer;
    float attackDuration;
    int currentSwing = -1; // 0-3 combo, 4 = pesado RMB
    float bufferedClickTimer;
    Transform swordPivot;
    CharacterRig rig;

    void Awake()
    {
        Instance = this;
        swordPivot = CharacterRig.FindDeep(transform, "SwordPivot");
        rig = GetComponent<CharacterRig>();
    }

    public void GainTinta(float amount)
    {
        Tinta = Mathf.Clamp(Tinta + amount, 0f, MaxTinta);
    }

    public void SetTinta(float value)
    {
        Tinta = Mathf.Clamp(value, 0f, MaxTinta);
    }

    void Update()
    {
        if (comboResetTimer > 0f)
        {
            comboResetTimer -= Time.deltaTime;
            if (comboResetTimer <= 0f) comboIndex = 0;
        }
        if (bufferedClickTimer > 0f) bufferedClickTimer -= Time.deltaTime;

        bool locked = VillainController.Instance != null && VillainController.Instance.ControlLocked;

        if (!locked && SagaInput.AttackDown) bufferedClickTimer = 0.15f;

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            AnimateSword();
            if (attackTimer <= 0f) ResetSword();
        }
        else if (!locked)
        {
            if (SagaInput.HeavyHeld)
            {
                chargeTimer += Time.deltaTime;
                if (chargeTimer > 0.25f && chargeTimer < 1.25f)
                    SimpleVFX.TrailPuff(transform.position + Vector3.up * 1.8f,
                        new Color(0.75f, 0.45f, 1f, 0.8f), 0.45f);
            }
            else if (chargeTimer > 0f)
            {
                float charge = chargeTimer;
                chargeTimer = 0f;
                StartHeavy(charge);
            }
            else if (bufferedClickTimer > 0f)
            {
                bufferedClickTimer = 0f;
                StartComboHit();
            }
        }
    }

    void StartComboHit()
    {
        SagaAudio.Swing();
        ComboHit hit = Combo[comboIndex];
        currentSwing = comboIndex;
        attackDuration = hit.Duration;
        attackTimer = hit.Duration;
        comboResetTimer = ComboWindow;

        if (hit.LungeSpeed > 0f && VillainController.Instance != null)
            VillainController.Instance.ExternalVelocity = transform.forward * hit.LungeSpeed;

        bool lastHit = comboIndex == Combo.Count - 1;
        ApplyHit(hit.Damage, hit.Range, hit.Angle, hit.KnockForce, lastHit);
        comboIndex = lastHit ? 0 : comboIndex + 1;
    }

    float chargeTimer;
    public float Charge01 { get { return Mathf.Clamp01(chargeTimer / 0.9f); } }

    void StartHeavy(float charge = 0f)
    {
        SagaAudio.Swing();
        currentSwing = 4;
        attackDuration = HeavyDuration;
        attackTimer = HeavyDuration;
        comboIndex = 0;
        float k = Mathf.Clamp01((charge - 0.25f) / 0.65f);
        float dmg = HeavyDamage + k * 24f; // Ruptura de Tinta ate +24
        if (k > 0.1f)
        {
            SagaAudio.Heavy();
            SimpleVFX.SpawnRing(transform.position,
                new Color(0.8f, 0.45f, 1f, 0.95f), 3f + k * 2f, 0.6f);
            if (VillainController.Instance != null)
                VillainController.Instance.ExternalVelocity =
                    transform.forward * (3f + k * 5f);
        }
        ApplyHit(dmg, HeavyRange + k * 0.5f, HeavyAngle, 6f + k * 5f, true);
    }

    void ApplyHit(float damage, float range, float angle, float knockForce, bool heavyHit)
    {
        float finalDamage = damage;
        float finalRange = range;
        float finalAngle = angle;
        if (RangedMode)
        {
            finalDamage = RangedDamage;
            finalRange = RangedRange;
            finalAngle = RangedAngle;
        }
        finalDamage *= DamageMultiplier;

        Color vfxColor = RangedMode
            ? new Color(0.75f, 0.5f, 1f, 0.55f)
            : new Color(1f, 1f, 1f, 0.4f);
        SimpleVFX.SpawnCone(transform.position, transform.forward, finalRange, finalAngle, vfxColor);

        List<Enemy> targets = CombatShapes.EnemiesInCone(
            transform.position, transform.forward, finalRange, finalAngle);
        foreach (Enemy e in targets)
        {
            Vector3 dir = e.transform.position - transform.position;
            bool killed = e.TakeDamage(finalDamage, dir, knockForce, heavyHit);
            if (heavyHit) SagaProgress.NoteHeavy(); else SagaProgress.NoteCombo();
            SimpleVFX.Burst(e.transform.position + Vector3.up * 1.1f,
                heavyHit ? new Color(1f, 0.8f, 0.3f) : new Color(0.85f, 0.6f, 1f),
                heavyHit ? 18 : 10);
            GainTinta(heavyHit ? 4f : 2f);
            if (killed) { GainTinta(6f); SagaFeedback.SlowMo(0.22f, 0.55f); SagaFeedback.Shake(0.3f); }
        }

        // Game feel: hit-stop + tremor proporcionais ao golpe.
        if (heavyHit)
            SimpleVFX.SpawnRing(transform.position + transform.forward * 1.6f,
                new Color(0.8f, 0.55f, 1f, 0.85f), 3.2f, 0.5f);
        if (targets.Count > 0)
        {
            SagaFeedback.HitStop(heavyHit ? 0.1f : 0.045f);
            SagaFeedback.Shake(heavyHit ? 0.16f : 0.05f);
        }
    }

    System.Collections.IEnumerator HitStop()
    {
        Time.timeScale = 0.08f;
        yield return new WaitForSecondsRealtime(0.045f);
        Time.timeScale = 1f;
    }

    void AnimateSword()
    {
        if (attackDuration <= 0f) return;
        float t = 1f - Mathf.Clamp01(attackTimer / attackDuration);
        if (rig != null)
        {
            rig.AttackIndex = currentSwing;
            rig.AttackT = t;
        }
        if (swordPivot != null)
        {
            Vector3 tip = swordPivot.position + swordPivot.up * 2.1f;
            SimpleVFX.TrailPuff(tip, RangedMode
                ? new Color(0.8f, 0.55f, 1f, 0.8f)
                : DamageMultiplier > 1f
                    ? new Color(1f, 0.62f, 0.25f, 0.8f)
                    : new Color(0.9f, 0.85f, 1f, 0.65f), 0.22f);
        }
        if (swordPivot == null) return;
        float yaw;
        switch (currentSwing)
        {
            case 0: yaw = Mathf.Lerp(-70f, 70f, t); break;   // esq -> dir
            case 1: yaw = Mathf.Lerp(70f, -70f, t); break;   // dir -> esq
            case 2: yaw = 0f; break;                          // vertical (pitch abaixo)
            default: yaw = Mathf.Lerp(-40f, 40f, t); break;
        }
        float pitch = currentSwing == 2 ? Mathf.Lerp(-80f, 55f, t) : 0f;
        swordPivot.localRotation = Quaternion.Euler(90f + pitch, yaw, 0f);
    }

    void ResetSword()
    {
        if (rig != null) rig.AttackIndex = -1;
        if (swordPivot != null) swordPivot.localRotation = Quaternion.Euler(90f, 0f, 0f);
        currentSwing = -1;
    }
}
