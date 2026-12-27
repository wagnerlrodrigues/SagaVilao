using UnityEngine;

/// <summary>
/// Movimento do Vilao: WASD relativo a camera isometrica, mira no mouse,
/// vida e retorno ao inicio do encontro ao morrer (checkpoint aprovado).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class VillainController : MonoBehaviour
{
    public static VillainController Instance { get; private set; }

    [Header("Movimento (documentacao)")]
    public float MoveSpeed = 5f;
    public float TurnSpeed = 18f;
    public float Gravity = 20f;

    [Header("Vida")]
    public float MaxHealth = 100f;
    public float Health { get; private set; }

    /// <summary>Bloqueia movimento/mira (ex.: canal do especial).</summary>
    public bool ControlLocked;
    /// <summary>Velocidade externa temporaria (investida do golpe 4).</summary>
    public Vector3 ExternalVelocity;

    [Header("Esquiva / Stamina")]
    public float MaxStamina = 100f;
    public float Stamina { get; private set; }
    public float DodgeCost = 28f;
    public int Potions = 2;
    public bool IsDodging { get { return dodgeTimer > 0f; } }
    /// <summary>Mira travada no Heroi (Tab/F alterna).</summary>
    public bool LockOn = true;
    float dodgeTimer;
    float dodgeCooldown;
    Vector3 dodgeDir;
    Transform bodyTransform;
    CharacterRig rig;

    CharacterController cc;
    float verticalVelocity;
    Vector3 spawnPos;
    float hurtFlashTimer;
    Renderer bodyRenderer;
    Color baseColor;

    void Awake()
    {
        Instance = this;
        cc = GetComponent<CharacterController>();
        Health = MaxHealth;
        Stamina = MaxStamina;
        spawnPos = transform.position;
        bodyTransform = transform.Find("Body");
        rig = GetComponent<CharacterRig>();
        Transform body = transform.Find("Body");
        if (body != null)
        {
            bodyRenderer = body.GetComponent<Renderer>();
            if (bodyRenderer != null) baseColor = bodyRenderer.material.color;
        }
    }

    public void TakeDamage(float amount)
    {
        if (Health <= 0f || IsDodging) return; // i-frames da esquiva
        Health -= amount;
        SagaAudio.Hurt();
        SagaProgress.BreakCombo();
        DamageNumbers.Show(transform.position, amount, false, true);
        hurtFlashTimer = 0.15f;
        if (VillainCombat.Instance != null) VillainCombat.Instance.GainTinta(5f);
        SimpleVFX.SpawnDamageNumber(transform.position, amount, new Color(1f, 0.45f, 0.45f));
        if (Health <= 0f) RespawnAtEncounterStart();
    }

    public void ResetForDuel()
    {
        cc.enabled = false;
        transform.position = spawnPos;
        cc.enabled = true;
        Health = MaxHealth;
        Stamina = MaxStamina;
        ControlLocked = false;
        ExternalVelocity = Vector3.zero;
    }

    void RespawnAtEncounterStart()
    {
        // "Pagina rasgada": volta ao inicio do encontro, vida cheia,
        // metade da tinta, recompensas mantidas.
        cc.enabled = false;
        transform.position = spawnPos;
        cc.enabled = true;
        Health = MaxHealth;
        if (VillainCombat.Instance != null)
            VillainCombat.Instance.SetTinta(VillainCombat.Instance.Tinta * 0.5f);
        SagaAudio.Defeat();
        Potions = 2;
        SagaProgress.RegisterDeath();
        string[] loseLines = {
            "Narrador: 'Pagina rasgada! O Vilao volta... e o Heroi comemora cedo demais.'",
            "Narrador: 'E o Heroi venceu! Como estava escrito! Pode aplaudir.'",
            "Narrador: 'Derrota do Vilao: um classico. A tinta ainda esta fresca.'",
            "Narrador: 'Fim do capitulo! A proxima pagina e sua, se tiver coragem.'" };
        SagaFeedback.Toast(loseLines[SagaProgress.Deaths % loseLines.Length], 3.2f);
        SagaAchievements.Check();
        SimpleVFX.SpawnDisc(transform.position, 1.4f, new Color(0.65f, 0.4f, 1f, 0.8f), 0.6f);
        if (Hero.Instance != null) Hero.Instance.ResetDuel();
    }

    void Update()
    {
        if (hurtFlashTimer > 0f)
        {
            hurtFlashTimer -= Time.deltaTime;
            if (bodyRenderer != null)
                bodyRenderer.material.color = hurtFlashTimer > 0f ? Color.white : baseColor;
        }

        Stamina = Mathf.Min(MaxStamina, Stamina + 26f * Time.deltaTime);
        dodgeCooldown -= Time.deltaTime;

        Vector3 move = Vector3.zero;
        if (dodgeTimer > 0f)
        {
            dodgeTimer -= Time.deltaTime;
            move = dodgeDir * 11.5f;
            if (bodyTransform != null)
            {
                float t = 1f - Mathf.Clamp01(dodgeTimer / 0.38f);
                bodyTransform.localRotation = Quaternion.Euler(t * 360f, 0f, 0f);
                if (dodgeTimer <= 0f) bodyTransform.localRotation = Quaternion.identity;
            }
        }
        else if (!ControlLocked)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 fwd = cam.forward; fwd.y = 0f; fwd.Normalize();
            Vector3 right = cam.right; right.y = 0f; right.Normalize();
            move = (right * h + fwd * v);
            if (move.sqrMagnitude > 1f) move.Normalize();
            move *= MoveSpeed;

            // Esquiva/rolamento: Espaco ou Shift, custa stamina, i-frames.
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift)) &&
                dodgeCooldown <= 0f && Stamina >= DodgeCost)
            {
                Stamina -= DodgeCost;
                dodgeCooldown = 0.55f;
                dodgeTimer = 0.38f;
                dodgeDir = move.sqrMagnitude > 0.1f ? move.normalized : transform.forward;
                SimpleVFX.Burst(transform.position + Vector3.up * 0.4f,
                    new Color(0.75f, 0.55f, 1f), 8);
                move = dodgeDir * 11.5f;
            }

            if (Input.GetKeyDown(KeyCode.V) && Potions > 0 && Health < MaxHealth)
            {
                Potions--;
                Health = Mathf.Min(MaxHealth, Health + MaxHealth * 0.35f);
                SagaAudio.Heal();
                SimpleVFX.Burst(transform.position + Vector3.up * 1.8f,
                    new Color(0.75f, 0.45f, 1f), 18);
                SagaFeedback.Toast("Vilao: 'Tinta fresca. Delicia.' (" + Potions + " restantes)", 2f);
            }
            if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.F))
            {
                LockOn = !LockOn;
                SagaFeedback.Toast(LockOn
                    ? "Mira travada no Heroi (Tab/F destrava)"
                    : "Mira livre no mouse (Tab/F trava no Heroi)", 1.6f);
            }
            if (LockOn && Hero.Instance != null && !Hero.Instance.Defeated)
            {
                Vector3 dir = Hero.Instance.transform.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.04f)
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation(dir.normalized),
                        1f - Mathf.Exp(-TurnSpeed * Time.deltaTime));
            }
            else AimAtMouse();
        }

        if (cc.isGrounded) verticalVelocity = -1f;
        else verticalVelocity -= Gravity * Time.deltaTime;

        if (rig != null)
            rig.Speed01 = Mathf.Clamp01(move.magnitude / MoveSpeed);
        Vector3 velocity = move + ExternalVelocity + Vector3.up * verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
        ExternalVelocity = Vector3.Lerp(ExternalVelocity, Vector3.zero, 10f * Time.deltaTime);

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -12f, 12f);
        p.z = Mathf.Clamp(p.z, -12f, 12f);
        transform.position = p;
    }

    void AimAtMouse()
    {
        if (Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        var ground = new Plane(Vector3.up, Vector3.zero);
        float enter;
        if (!ground.Raycast(ray, out enter)) return;
        Vector3 target = ray.GetPoint(enter);
        Vector3 dir = target - transform.position; dir.y = 0f;
        if (dir.sqrMagnitude < 0.04f) return;
        Quaternion want = Quaternion.LookRotation(dir.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, want,
            1f - Mathf.Exp(-TurnSpeed * Time.deltaTime));
    }
}
