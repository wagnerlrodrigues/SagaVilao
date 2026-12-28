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
    float parryTimer;
    public bool ParryActive { get { return parryTimer > 0f; } }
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
        if (ParryActive)
        {
            parryTimer = 0f;
            SagaAudio.Parry();
            SagaFeedback.HitStop(0.07f);
            SagaFeedback.Toast("Vilao: 'Li esse golpe antes. Pagina conhecida.'", 1.8f);
            if (Hero.Instance != null) Hero.Instance.Parried();
            return;
        }
        Health -= amount;
        SagaProgress.FightDamageTaken += amount;
        SagaAudio.Hurt();
        if (Random.value < 0.55f) SagaAudio.GruntVilao();
        SagaProgress.BreakCombo();
        DamageNumbers.Show(transform.position, amount, false, true);
        hurtFlashTimer = 0.15f;
        if (VillainCombat.Instance != null) VillainCombat.Instance.GainTinta(5f);
        SimpleVFX.SpawnDamageNumber(transform.position, amount, new Color(1f, 0.45f, 0.45f));
        if (Health <= 0f) RespawnAtEncounterStart();
    }

    public void ApplyUpgrades()
    {
        MaxHealth = 100f + SagaUpgrades.Vida * 10f;
        MaxStamina = 100f + SagaUpgrades.Energia * 12f;
        Potions = 2 + SagaUpgrades.Essencia;
        Health = MaxHealth;
        Stamina = MaxStamina;
    }

    public void ResetForDuel()
    {
        ApplyUpgrades();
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
        SagaScript.VillainDefeated(null);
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
            if (SagaInput.DodgeDown &&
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

            if (parryTimer > 0f) parryTimer -= Time.deltaTime;
            if (SagaInput.ParryDown)
            {
                parryTimer = 0.28f;
                SimpleVFX.SpawnDisc(transform.position, 1.5f,
                    new Color(0.6f, 0.9f, 1f, 0.85f), 0.35f);
            }
            if (SagaInput.DashDown && Stamina >= 25f)
            {
                // Rasgo Sombrio: dash ofensivo.
                Stamina -= 25f;
                ExternalVelocity = transform.forward * 15f;
                SagaAudio.Swing();
                SimpleVFX.TrailPuff(transform.position + Vector3.up * 1.4f,
                    new Color(0.55f, 0.3f, 0.95f, 0.85f), 0.7f);
                if (Hero.Instance != null && !Hero.Instance.Defeated &&
                    Vector3.Distance(transform.position, Hero.Instance.transform.position) < 3.4f)
                    Hero.Instance.TakeDamage(12f, transform.forward, 4f, false);
            }
            if (SagaInput.PotionDown && Potions > 0 && Health < MaxHealth)
            {
                Potions--;
                Health = Mathf.Min(MaxHealth, Health + MaxHealth * 0.35f);
                SagaAudio.Heal();
                SimpleVFX.Burst(transform.position + Vector3.up * 1.8f,
                    new Color(0.75f, 0.45f, 1f), 18);
                SagaFeedback.Toast("Vilao: 'Tinta fresca. Delicia.' (" + Potions + " restantes)", 2f);
            }
            if (SagaInput.LockDown)
            {
                LockOn = !LockOn;
                SagaFeedback.Toast(LockOn
                    ? "Mira travada no Heroi (Tab/F destrava)"
                    : "Mira livre no mouse (Tab/F trava no Heroi)", 1.6f);
            }
            // Mira travada: inimigo vivo mais proximo (Heroi ou guardas).
            Enemy lockTarget = null;
            if (LockOn)
            {
                float best = 20f;
                foreach (Enemy e in Enemy.All)
                {
                    if (e == null || !e.IsAlive) continue;
                    float d = Vector3.Distance(transform.position, e.transform.position);
                    if (d < best) { best = d; lockTarget = e; }
                }
            }
            if (lockTarget != null)
            {
                Vector3 dir = lockTarget.transform.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.04f)
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation(dir.normalized),
                        1f - Mathf.Exp(-TurnSpeed * Time.deltaTime));
            }
            else if (SagaInput.PadConnected)
            {
                // No controle, sem alvo: encara a direcao do movimento.
                if (move.sqrMagnitude > 0.1f)
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation(move.normalized),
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
        // Limite por modo: precisa alcancar a saida de cada capitulo.
        float boundX = 12f, boundZMin = -12f, boundZMax = 12f;
        switch (SagaMode.Current)
        {
            case 1: boundX = 29f; boundZMin = -29f; boundZMax = 32f; break;
            case 2: boundX = 29f; boundZMin = -29f; boundZMax = 76f; break;
            case 3: boundX = 29f; boundZMin = -29f; boundZMax = 29f; break;
            case 4: case 5:
                boundX = 29f; boundZMin = -29f; boundZMax = 38f; break;
        }
        p.x = Mathf.Clamp(p.x, -boundX, boundX);
        p.z = Mathf.Clamp(p.z, boundZMin, boundZMax);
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
