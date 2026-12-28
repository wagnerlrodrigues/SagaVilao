using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inimigo de teste (perseguidor): persegue o Vilao, mostra a vida,
/// sofre lentidao da aura, recebe dano, ataca de perto com telegrafia
/// e renasce ao morrer para o teste continuar.
/// </summary>
public class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> All = new List<Enemy>();

    [Header("Atributos (GDD: perseguidor)")]
    public float MaxHealth = 30f;
    public float MoveSpeed = 2.6f;
    public float AttackDamage = 8f;
    public float AttackRange = 1.35f;
    public float AttackCooldown = 1.4f;
    public float TelegraphTime = 0.5f;
    public float RespawnTime = 2.5f;
    public float Bounds = 12f;

    public float Health { get; protected set; }
    public bool IsAlive { get { return Health > 0f; } }

    protected Vector3 spawnPos;
    float slowUntil;
    float slowFactor = 1f;
    float attackTimer;
    float telegraphTimer = -1f;
    float respawnTimer = -1f;
    float flashTimer;
    Vector3 knockVelocity;
    protected Renderer bodyRenderer;
    protected Color baseColor;
    protected GameObject barBg;
    protected GameObject barFg;

    protected virtual void Awake()
    {
        spawnPos = transform.position;
        Health = MaxHealth;
        bodyRenderer = GetComponentInChildren<Renderer>();
        if (bodyRenderer != null) baseColor = bodyRenderer.material.color;
        CreateHealthBar();
    }

    void OnEnable() { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void CreateHealthBar()
    {
        barBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        barBg.name = "EnemyHP_Bg";
        Destroy(barBg.GetComponent<Collider>());
        barBg.transform.localScale = new Vector3(0.95f, 0.13f, 1f);
        barBg.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(new Color(0.12f, 0.12f, 0.12f));

        barFg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        barFg.name = "EnemyHP_Fg";
        Destroy(barFg.GetComponent<Collider>());
        barFg.transform.localScale = new Vector3(0.9f, 0.09f, 1f);
        barFg.GetComponent<Renderer>().material = SimpleVFX.OpaqueMat(new Color(0.35f, 0.9f, 0.35f));
    }

    public void ApplySlow(float factor, float duration)
    {
        slowFactor = Mathf.Clamp(factor, 0.1f, 1f);
        slowUntil = Time.time + duration;
    }

    /// <returns>true se este golpe derrotou o inimigo.</returns>
    public virtual bool TakeDamage(float amount, Vector3 knockDir, float knockForce, bool heavyHit = false)
    {
        if (!IsAlive) return false;
        Health -= amount;
        flashTimer = 0.12f;
        knockDir.y = 0f;
        if (knockDir.sqrMagnitude > 0.001f)
            knockVelocity += knockDir.normalized * knockForce;
        SimpleVFX.SpawnDamageNumber(transform.position, amount, Color.white);
        if (Health <= 0f)
        {
            Die();
            return true;
        }
        return false;
    }

    protected virtual void Die()
    {
        respawnTimer = RespawnTime;
        telegraphTimer = -1f;
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        if (barBg != null) barBg.SetActive(false);
        if (barFg != null) barFg.SetActive(false);
        SimpleVFX.SpawnDisc(transform.position, 0.9f, new Color(1f, 0.4f, 0.4f, 0.7f), 0.5f);
    }

    protected virtual void Respawn()
    {
        Health = MaxHealth;
        transform.position = spawnPos;
        knockVelocity = Vector3.zero;
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = true;
        if (barBg != null) barBg.SetActive(true);
        if (barFg != null) barFg.SetActive(true);
    }

    protected virtual void Update()
    {
        if (!IsAlive)
        {
            if (respawnTimer > 0f)
            {
                respawnTimer -= Time.deltaTime;
                if (respawnTimer <= 0f) Respawn();
            }
            return;
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (bodyRenderer != null)
                bodyRenderer.material.color = flashTimer > 0f ? Color.white : baseColor;
        }

        VillainController player = VillainController.Instance;
        if (player == null) return;

        float speedMul = Time.time < slowUntil ? slowFactor : 1f;
        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (dist > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(toPlayer.normalized), 10f * Time.deltaTime);

        attackTimer -= Time.deltaTime;

        if (telegraphTimer >= 0f)
        {
            // Telegrafia: pisca antes de golpear.
            telegraphTimer -= Time.deltaTime;
            if (bodyRenderer != null)
                bodyRenderer.material.color = Mathf.Sin(Time.time * 30f) > 0f
                    ? new Color(1f, 0.75f, 0.2f) : baseColor;
            if (telegraphTimer < 0f)
            {
                if (bodyRenderer != null) bodyRenderer.material.color = baseColor;
                if (dist <= AttackRange + 0.35f) player.TakeDamage(AttackDamage);
                attackTimer = AttackCooldown;
            }
        }
        else if (dist > AttackRange)
        {
            transform.position += toPlayer.normalized * MoveSpeed * speedMul * Time.deltaTime;
        }
        else if (attackTimer <= 0f)
        {
            telegraphTimer = TelegraphTime / Mathf.Max(speedMul, 0.35f);
        }

        if (knockVelocity.sqrMagnitude > 0.01f)
        {
            transform.position += knockVelocity * Time.deltaTime;
            knockVelocity = Vector3.Lerp(knockVelocity, Vector3.zero, 8f * Time.deltaTime);
        }

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -Bounds, Bounds);
        p.z = Mathf.Clamp(p.z, -Bounds, Bounds);
        p.y = 0f;
        transform.position = p;
    }

    void LateUpdate()
    {
        if (barBg == null || Camera.main == null) return;
        float frac = Mathf.Clamp01(Health / MaxHealth);
        Vector3 pos = transform.position + Vector3.up * 2.45f;
        Quaternion rot = Camera.main.transform.rotation;
        barBg.transform.position = pos;
        barBg.transform.rotation = rot;
        Vector3 right = Camera.main.transform.right;
        Vector3 fwd = Camera.main.transform.forward;
        barFg.transform.position = pos - right * (1f - frac) * 0.45f - fwd * 0.02f;
        barFg.transform.rotation = rot;
        barFg.transform.localScale = new Vector3(0.9f * frac, 0.09f, 1f);
    }

    void OnDestroy()
    {
        if (barBg != null) Destroy(barBg);
        if (barFg != null) Destroy(barFg);
    }
}
