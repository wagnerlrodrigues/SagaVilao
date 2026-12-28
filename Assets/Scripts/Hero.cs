using UnityEngine;

/// <summary>
/// O Heroi: unico oponente do duelo Vilao vs Heroi.
/// Skills: bloquear (com parry e quebra de guarda), rolar/desviar
/// com invencibilidade, pular com ataque em area, investida cortante,
/// combo de espada e pocao de cura (uma vez, interrompivel).
/// </summary>
public class Hero : Enemy
{
    public static Hero Instance { get; private set; }
    public bool Defeated { get; private set; }
    public string CurrentState { get { return state.ToString(); } }

    enum State { Chase, Strafe, Telegraph, Attack, Block, Roll, Jump, Dash, Stagger, Heal, Dead }

    [Header("Heroi")]
    public float HeroHealth = 150f;
    public float HeroSpeed = 3.4f;
    public float SwordDamage = 11f;
    public float SlamDamage = 15f;
    public float DashDamage = 13f;

    State state = State.Chase;
    float stateTimer;
    float decisionTimer;
    float rollCooldown, blockCooldown, jumpCooldown, dashCooldown, attackCooldown;
    float blockAge;
    bool parryWindowUsed;
    // Cura estilo soulslike: cargas limitadas, gole demorado e punivel.
    public int EstusCharges { get; private set; }
    public int EstusMax = 2;
    public float EstusHealPercent = 0.28f;
    float healCooldown;
    bool healApplied;
    // Postura: enche ao bloquear; cheia = quebra de guarda longa.
    public float Posture { get; private set; }
    public float PostureMax = 100f;
    public bool Phase2 { get; private set; }
    int healLineIndex;
    public int Level { get; private set; } = 1;
    float fear;            // 0 corajoso .. 1 apavorado
    float preferredRange = 2.0f;
    Vector3 rollDir, dashDir, jumpFrom, jumpTo;
    bool dashHitDone;
    Transform bodyTransform;
    CharacterRig rig;
    float swingTimer;
    Transform swordPivot;
    GameObject shield;
    float strafeDir = 1f;
    float strafeTimer;
    int comboStep;            // Nv.4: combo duplo
    float pageCooldown;       // Nv.9: invocacao de pagina
    GameObject pageProj; Vector3 pageVel; bool pageActive;

    protected override void Awake()
    {
        Instance = this;
        SagaProgress.Load();
        ApplyLevel();
        MaxHealth = HeroHealth;
        MoveSpeed = HeroSpeed;
        AttackDamage = SwordDamage;
        EstusCharges = EstusMax;
        base.Awake();
        bodyTransform = transform.Find("Body");
        rig = GetComponent<CharacterRig>();
        swordPivot = CharacterRig.FindDeep(transform, "SwordPivot");
        Transform sh = CharacterRig.FindDeep(transform, "Shield");
        if (sh != null) { shield = sh.gameObject; shield.SetActive(false); }
    }

    /// <summary>Nivel/aprendizado: cada derrota ele volta mais forte e esperto.</summary>
    void ApplyLevel()
    {
        Level = SagaProgress.HeroLevel;
        int lv = Level - 1;
        HeroHealth = 150f + lv * 14f;
        SwordDamage = 11f * (1f + lv * 0.06f);
        SlamDamage = 15f * (1f + lv * 0.06f);
        DashDamage = 13f * (1f + lv * 0.06f);
        HeroSpeed = 3.4f * (1f + lv * 0.02f);
        EstusMax = Level >= 6 ? 3 : 2;
        // Medo cresce com o nivel (ele lembra das derrotas) e com a vida baixa.
        fear = Mathf.Clamp01(lv * 0.09f);
        preferredRange = 2.0f + fear * 1.5f;
    }

    public void ResetDuel()
    {
        SagaProgress.FightStart = Time.time;
        SagaProgress.FightDamageDealt = 0f;
        SagaProgress.FightDamageTaken = 0f;
        SagaBootstrap.ApplyArenaEvolution();
        ApplyLevel();
        MaxHealth = HeroHealth;
        MoveSpeed = HeroSpeed;
        AttackDamage = SwordDamage;
        Defeated = false;
        if (rig != null) rig.Dead = false;
        EstusCharges = EstusMax;
        Posture = 0f;
        Phase2 = false;
        healCooldown = 0f;
        state = State.Chase;
        Health = MaxHealth;
        transform.position = spawnPos;
        SagaStory.SetObjective("Derrote o Heroi Nv." + Level + " (" +
            SagaProgress.HeroTitle(Level) + ") - ele aprende a cada derrota",
            spawnPos);
        transform.rotation = Quaternion.LookRotation(Vector3.back);
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) r.enabled = true;
        if (shield != null) shield.SetActive(false);
        if (barBg != null) barBg.SetActive(true);
        if (barFg != null) barFg.SetActive(true);
    }

    public override bool TakeDamage(float amount, Vector3 knockDir, float knockForce, bool heavyHit = false)
    {
        if (Defeated || !IsAlive) return false;

        // Rolando ou no ar: invencivel.
        if (state == State.Roll || state == State.Jump)
        {
            SimpleVFX.SpawnDamageNumber(transform.position, 0f, Color.cyan);
            // Nv.2 Esquiva Perfeita: desviar de golpe vira contra-ataque.
            if (Level >= 2 && state == State.Roll && attackCooldown <= 0f &&
                Random.value < 0.45f)
            {
                SagaFeedback.Toast("Heroi: 'Esquiva perfeita! Aprendi apanhando!'", 1.8f);
                SagaAudio.TauntHeroi();
                attackCooldown = 0.9f;
                SetState(State.Telegraph, 0.32f);
            }
            return false;
        }

        VillainController player = VillainController.Instance;
        bool fromFront = player != null &&
            Vector3.Dot(transform.forward,
                (player.transform.position - transform.position).normalized) > 0.25f;

        if (state == State.Block && fromFront)
        {
            Posture += heavyHit ? 55f : 26f;
            if (Posture >= PostureMax)
            {
                Posture = 0f;
                SetState(State.Stagger, 2.6f);
                SagaFeedback.Toast("Narrador: 'A guarda dele se partiu como capa de livro velho! Isso nao estava no sumario!'");
                SagaAudio.Heavy(); SagaAchievements.NoteGuardBreak(); SagaFeedback.HitStop(0.09f);
                SagaFeedback.Shake(0.22f);
                SimpleVFX.SpawnDisc(transform.position, 1.8f, new Color(1f, 0.75f, 0.2f, 0.95f), 0.7f);
                return base.TakeDamage(amount * 0.6f, knockDir, knockForce * 0.7f, heavyHit);
            }
            if (heavyHit)
            {
                // Pesado quebra a guarda.
                SetState(State.Stagger, 1.6f);
                SimpleVFX.SpawnDisc(transform.position, 1.3f, new Color(1f, 0.8f, 0.2f, 0.8f), 0.5f);
                return base.TakeDamage(amount * 0.5f, knockDir, knockForce * 0.6f, heavyHit);
            }
            if (blockAge < (Level >= 5 ? 0.3f : 0.2f) && !parryWindowUsed)
            {
                // Parry: anula e contra-ataca.
                parryWindowUsed = true;
                SagaAudio.Parry();
                SagaFeedback.HitStop(0.06f);
                SimpleVFX.SpawnDisc(transform.position, 1.1f, new Color(0.5f, 0.9f, 1f, 0.9f), 0.4f);
                StartDash();
                return false;
            }
            // Bloqueio normal: dano bem reduzido, sem empurrao.
            SagaAudio.Block();
            if (Level >= 3 && Random.value < 0.4f)
            {
                // Nv3+: contra-ataque apos bloquear.
                SagaFeedback.Toast("Heroi: 'Aprendi essa no capitulo passado!'", 1.8f);
                StartDash();
            }
            SimpleVFX.SpawnDamageNumber(transform.position, amount * 0.15f, Color.yellow);
            return base.TakeDamage(amount * 0.15f, Vector3.zero, 0f, heavyHit);
        }

        if (state == State.Stagger) amount *= 1.5f; // janela de punicao
        if (state == State.Heal && heavyHit && !healApplied)
        {
            // Interrompe o gole: a carga se perde, como num soulslike.
            SetState(State.Stagger, 1.1f);
            SagaProgress.NoteHealPunish();
            SagaFeedback.Toast("Heroi: 'Ei! Pausa para o lanche e regra de duelo!'");
        }
        if (heavyHit) SagaAudio.Heavy(); else SagaAudio.Hit();
        DamageNumbers.Show(transform.position, amount, heavyHit || state == State.Stagger, false);
        SagaProgress.NoteComboHit();
        SagaProgress.FightDamageDealt += amount;
        bool killed = base.TakeDamage(amount, knockDir, knockForce * 0.45f, heavyHit);
        if (!killed && Random.value < 0.5f) SagaAudio.GruntHeroi();
        if (!killed && Level >= 7 && Phase2 && Health < MaxHealth * 0.25f &&
            MoveSpeed < HeroSpeed * 1.35f)
        {
            MoveSpeed = HeroSpeed * 1.38f;
            SagaFeedback.Toast("Narrador: 'O HEROI SEM FINAL! Ele nao tem mais nada a perder!'", 3.2f);
            SagaFeedback.Shake(0.25f);
            SimpleVFX.SpawnRing(transform.position, new Color(1f, 0.3f, 0.5f, 0.95f), 3.6f, 0.7f);
        }
        if (!killed && !Phase2 && Health < MaxHealth * 0.5f)
        {
            Phase2 = true;
            MoveSpeed = HeroSpeed * 1.18f;
            SagaFeedback.Toast("Narrador: 'O Heroi esta furioso! Isso nao estava no meu epilogo!'", 3.2f);
            SagaFeedback.Shake(0.18f);
            // A historia se quebra: o ceu e a neblina ficam roxos.
            RenderSettings.fogColor = new Color(0.55f, 0.38f, 0.72f);
            if (Camera.main != null)
                Camera.main.backgroundColor = new Color(0.5f, 0.34f, 0.68f);
            SimpleVFX.SpawnDisc(transform.position, 2.2f, new Color(1f, 0.35f, 0.3f, 0.85f), 0.8f);
        }

        // Reacao defensiva aprendida: conhece seus habitos.
        if (!killed && state != State.Stagger && state != State.Heal)
        {
            float roll = Random.value;
            float lvBonus = (Level - 1) * 0.035f;
            // Se voce abusa do pesado, ele para de bloquear e rola mais.
            bool heavyAbuse = SagaProgress.HeavyHits > SagaProgress.ComboHits * 0.45f;
            float rollChance = 0.35f + lvBonus + (heavyAbuse ? 0.22f : 0f) + fear * 0.15f;
            float blockChance = rollChance + 0.25f + lvBonus +
                (SagaProgress.ComboHits > 40 ? 0.12f : 0f) - (heavyAbuse ? 0.15f : 0f);
            if (rollCooldown <= 0f && roll < rollChance) StartRoll();
            else if (blockCooldown <= 0f && roll < blockChance) StartBlock();
        }
        return killed;
    }

    protected override void Die()
    {
        SagaAudio.Victory();
        SagaProgress.RegisterWin();
        SagaAchievements.Check();
        if (Level >= 10 && string.IsNullOrEmpty(PlayerPrefs.GetString("saga_ending", "")))
            TestHUD.ShowEnding = true;
        string[] winLines = {
            "Narrador: 'O Vilao venceu. Isso sera tratado como erro de impressao.'",
            "Narrador: 'Fim do capitulo. Ninguem leu, ta? Foi um rascunho.'",
            "Narrador: 'Eu avisei que o final era feliz. Tecnicamente, para alguem.'",
            "Narrador: 'Parabens, Vilao. Vou ali chorar na margem.'" };
        SagaFeedback.Toast(winLines[SagaProgress.Wins % winLines.Length], 3.6f);
        SagaAudio.LaughVilao();
        SagaStory.SetObjective("Heroi derrotado! Enter/A: ele volta mais esperto (Nv." +
            Mathf.Min(10, Level + 1) + " - " + SagaScript.AbilityName(Mathf.Min(10, Level + 1)) + ")",
            transform.position);
        SagaScript.HeroDefeated(Level, null);
        if (VillainController.Instance != null &&
            VillainController.Instance.Health >= VillainController.Instance.MaxHealth)
            SagaAchievements.Unlock(1); // Nem um Arranhao
        Defeated = true;
        state = State.Dead;
        if (rig != null) rig.Dead = true;
        if (barBg != null) barBg.SetActive(false);
        if (barFg != null) barFg.SetActive(false);
        SimpleVFX.SpawnDisc(transform.position, 2.4f, new Color(1f, 0.85f, 0.3f, 0.9f), 1f);
        // Chuva de paginas da vitoria.
        for (int i = 0; i < 26; i++)
            SimpleVFX.Burst(transform.position + Vector3.up * (3f + i * 0.14f) +
                new Vector3(Random.Range(-2.4f, 2.4f), 0f, Random.Range(-2.4f, 2.4f)),
                new Color(1f, 0.94f, 0.8f), 2);
    }

    void SpawnPageProjectile(VillainController player)
    {
        if (pageProj == null)
        {
            pageProj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pageProj.name = "PaginaInvocada";
            Object.Destroy(pageProj.GetComponent<Collider>());
            pageProj.transform.localScale = new Vector3(0.7f, 0.95f, 0.06f);
            pageProj.GetComponent<Renderer>().material =
                SimpleVFX.OpaqueMat(new Color(0.98f, 0.94f, 0.82f));
        }
        pageProj.SetActive(true);
        pageProj.transform.position = transform.position + Vector3.up * 2.2f;
        Vector3 dir = (player.transform.position + Vector3.up * 1.4f) -
            pageProj.transform.position;
        pageVel = dir.normalized * 8.5f;
        pageActive = true;
    }

    void UpdatePageProjectile(VillainController player)
    {
        if (!pageActive || pageProj == null || player == null) return;
        // Teleguiado leve: curva em direcao ao Vilao.
        Vector3 want = ((player.transform.position + Vector3.up * 1.4f) -
            pageProj.transform.position).normalized * 8.5f;
        pageVel = Vector3.Lerp(pageVel, want, 1.6f * Time.deltaTime);
        pageProj.transform.position += pageVel * Time.deltaTime;
        pageProj.transform.rotation = Quaternion.Euler(
            Time.time * 420f, Time.time * 300f, 0f);
        SimpleVFX.TrailPuff(pageProj.transform.position,
            new Color(0.9f, 0.85f, 1f, 0.6f), 0.35f);
        if (Vector3.Distance(pageProj.transform.position,
                player.transform.position + Vector3.up * 1.4f) < 1.1f)
        {
            player.TakeDamage(9f);
            pageActive = false;
            pageProj.SetActive(false);
        }
        else if (pageProj.transform.position.y < 0.1f ||
                 Vector3.Distance(pageProj.transform.position, transform.position) > 30f)
        {
            pageActive = false;
            pageProj.SetActive(false);
        }
    }

    public void Parried()
    {
        if (Defeated) return;
        Posture += 34f;
        SetState(State.Stagger, 1.15f);
        SimpleVFX.SpawnDisc(transform.position, 1.4f,
            new Color(0.6f, 0.9f, 1f, 0.9f), 0.5f);
    }

    void SetState(State s, float duration)
    {
        state = s;
        stateTimer = duration;
        if (shield != null) shield.SetActive(s == State.Block);
        if (s != State.Roll && bodyTransform != null)
            bodyTransform.localRotation = Quaternion.identity;
    }

    void StartBlock()
    {
        blockCooldown = 3.2f;
        blockAge = 0f;
        parryWindowUsed = false;
        SetState(State.Block, 1.25f);
    }

    void StartRoll()
    {
        VillainController player = VillainController.Instance;
        rollCooldown = 2.6f;
        Vector3 away = player != null
            ? (transform.position - player.transform.position) : -transform.forward;
        away.y = 0f; away.Normalize();
        Vector3 side = new Vector3(away.z, 0f, -away.x) * (Random.value < 0.5f ? 1f : -1f);
        rollDir = (away * 0.7f + side * 0.7f).normalized;
        SetState(State.Roll, 0.45f);
    }

    void StartJump(VillainController player)
    {
        jumpCooldown = 6.5f;
        jumpFrom = transform.position;
        jumpTo = player.transform.position;
        SimpleVFX.SpawnDisc(jumpTo, 2.2f, new Color(1f, 0.3f, 0.25f, 0.55f), 0.85f);
        SetState(State.Jump, 0.85f);
    }

    void StartDash()
    {
        VillainController player = VillainController.Instance;
        if (player == null) return;
        dashCooldown = 5f;
        dashHitDone = false;
        dashDir = player.transform.position - transform.position;
        dashDir.y = 0f; dashDir.Normalize();
        transform.rotation = Quaternion.LookRotation(dashDir);
        SetState(State.Dash, 0.42f);
    }

    protected override void Update()
    {
        if (Defeated)
        {
            if (SagaInput.ConfirmDown)
            {
                ResetDuel();
                VillainController playerRef = VillainController.Instance;
                if (playerRef != null) playerRef.ResetForDuel();
            }
            return;
        }

        VillainController player = VillainController.Instance;
        if (player == null) return;

        fear = Mathf.Clamp01((Level - 1) * 0.09f +
            (1f - Health / MaxHealth) * 0.35f);
        preferredRange = 2.0f + fear * 1.5f;
        BuffSkill buff = VillainController.Instance != null
            ? VillainController.Instance.GetComponent<BuffSkill>() : null;
        if (buff != null && buff.IsActive && SagaProgress.BuffUses > 3)
            preferredRange += 1.1f; // aprendeu a esperar o buff acabar
        rollCooldown -= Time.deltaTime;
        blockCooldown -= Time.deltaTime;
        jumpCooldown -= Time.deltaTime;
        dashCooldown -= Time.deltaTime;
        attackCooldown -= Time.deltaTime;
        healCooldown -= Time.deltaTime;
        pageCooldown -= Time.deltaTime;
        UpdatePageProjectile(player);
        if (state != State.Block) Posture = Mathf.Max(0f, Posture - 7f * Time.deltaTime);
        decisionTimer -= Time.deltaTime;
        stateTimer -= Time.deltaTime;

        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;
        Vector3 dirToPlayer = dist > 0.01f ? toPlayer / dist : transform.forward;

        // Reacao ao ataque do Vilao de perto: rolar ou bloquear.
        VillainCombat combat = VillainCombat.Instance;
        if ((state == State.Chase || state == State.Strafe) && combat != null &&
            combat.IsAttacking && dist < 3.4f)
        {
            if (rollCooldown <= 0f && Random.value < 0.5f) { StartRoll(); return; }
            if (blockCooldown <= 0f) { StartBlock(); return; }
        }
        // Contra a aura do Vilao: sai de perto rolando.
        AuraSkill aura = player.GetComponent<AuraSkill>();
        float auraFear = SagaProgress.AuraUses > 4 ? 1.1f : 0f;
        if (aura != null && aura.IsActive && dist < aura.Radius + auraFear && rollCooldown <= 0f &&
            (state == State.Chase || state == State.Strafe))
        { StartRoll(); return; }

        switch (state)
        {
            case State.Roll:
            {
                transform.position += rollDir * 9.5f * Time.deltaTime;
                if (bodyTransform != null)
                {
                    float t = 1f - Mathf.Clamp01(stateTimer / 0.45f);
                    bodyTransform.localRotation = Quaternion.Euler(t * 360f, 0f, 0f);
                }
                if (stateTimer <= 0f) SetState(State.Chase, 0f);
                break;
            }
            case State.Block:
            {
                blockAge += Time.deltaTime;
                Face(dirToPlayer, 6f);
                if (stateTimer <= 0f) SetState(State.Chase, 0f);
                break;
            }
            case State.Jump:
            {
                float t = 1f - Mathf.Clamp01(stateTimer / 0.85f);
                Vector3 pos = Vector3.Lerp(jumpFrom, jumpTo, t);
                pos.y = Mathf.Sin(t * Mathf.PI) * 2.6f;
                transform.position = pos;
                Face(dirToPlayer, 8f);
                if (stateTimer <= 0f)
                {
                    transform.position = new Vector3(jumpTo.x, 0f, jumpTo.z);
                    SimpleVFX.SpawnRing(transform.position,
                        new Color(1f, 0.6f, 0.25f, 0.9f), 3.4f, 0.55f);
                    SimpleVFX.Burst(transform.position + Vector3.up * 0.4f,
                        new Color(1f, 0.7f, 0.35f), 22);
                    SagaFeedback.Shake(0.2f);
                    if (Vector3.Distance(player.transform.position, transform.position) <= 2.2f)
                        player.TakeDamage(SlamDamage);
                    SetState(State.Chase, 0f);
                }
                break;
            }
            case State.Dash:
            {
                transform.position += dashDir * 13f * Time.deltaTime;
                SimpleVFX.TrailPuff(transform.position + Vector3.up * 1f,
                    new Color(0.55f, 0.8f, 1f, 0.65f), 0.3f);
                if (!dashHitDone && dist < 1.5f)
                {
                    dashHitDone = true;
                    player.TakeDamage(DashDamage);
                }
                if (stateTimer <= 0f)
                {
                    if (Level >= 6 && !dashHitDone && Random.value < 0.55f)
                    {
                        dashHitDone = false;
                        dashDir = dirToPlayer;
                        SetState(State.Dash, 0.42f);
                    }
                    else SetState(State.Chase, 0f);
                }
                break;
            }
            case State.Telegraph:
            {
                Face(dirToPlayer, 5f);
                if (bodyRenderer != null)
                    bodyRenderer.material.color = Mathf.Sin(Time.time * 26f) > 0f
                        ? new Color(1f, 0.8f, 0.35f) : baseColor;
                if (stateTimer <= 0f)
                {
                    if (bodyRenderer != null) bodyRenderer.material.color = baseColor;
                    SimpleVFX.SpawnCone(transform.position, transform.forward, 2.5f, 85f,
                        new Color(0.55f, 0.8f, 1f, 0.5f));
                    SwingSword();
                    SagaAudio.GruntHeroi();
                    if (dist <= 2.5f &&
                        Vector3.Angle(transform.forward, dirToPlayer) <= 45f)
                        player.TakeDamage(SwordDamage);
                    // Nv.4 Combo Duplo: segundo golpe rapido em seguida.
                    if (Level >= 4 && comboStep == 0 && dist <= 3.2f)
                    {
                        comboStep = 1;
                        SetState(State.Telegraph, 0.3f);
                    }
                    else
                    {
                        comboStep = 0;
                        attackCooldown = 1.15f;
                        SetState(State.Chase, 0f);
                    }
                }
                break;
            }
            case State.Stagger:
                if (stateTimer <= 0f) SetState(State.Chase, 0f);
                break;
            case State.Heal:
            {
                if (Level >= 8 && !healApplied && dist < 2.6f && rollCooldown <= 0f)
                {
                    // Cura fingida: era isca!
                    EstusCharges++;
                    healCooldown = 2.5f;
                    SagaFeedback.Toast("Heroi: 'Era isca! Aprendi com um vilao.'", 2f);
                    StartRoll();
                    break;
                }
                // Gole soulslike: 1.9s no total, cura entra aos 1.0s.
                // Pesado antes disso interrompe e a carga se perde.
                if (!healApplied && stateTimer <= 0.9f)
                {
                    healApplied = true;
                    SagaAudio.Heal();
                    Health = Mathf.Min(MaxHealth, Health + MaxHealth * EstusHealPercent);
                    SimpleVFX.SpawnDisc(transform.position, 1.5f, new Color(1f, 0.85f, 0.3f, 0.9f), 0.8f);
                    SimpleVFX.Burst(transform.position + Vector3.up * 1.2f,
                        new Color(1f, 0.85f, 0.35f), 16);
                }
                if (stateTimer <= 0f) SetState(State.Chase, 0f);
                break;
            }
            default: // Chase / Strafe
            {
                Face(dirToPlayer, 7f);

                // Cura soulslike: com carga, vida baixa e espaco para o gole.
                if (EstusCharges > 0 && healCooldown <= 0f &&
                    Health < MaxHealth * (0.55f + fear * 0.18f) &&
                    dist > 4.2f + fear * 1.6f + (SagaProgress.HealPunishes > 2 ? 1.2f : 0f))
                {
                    EstusCharges--;
                    healCooldown = 6f;
                    healApplied = false;
                    string[] lines = {
                        "Heroi: 'Glub, glub... Sabor de vitoria com um toque de panico!'",
                        "Heroi: 'Nao me ataquem enquanto eu bebo! Educacao basica de duelo!'",
                        "Heroi: 'Era a ultima dose. Eu juro. Ok, tenho mais uma.'",
                        "Heroi: 'Vida recarregada! Onde eu estava? Ah, sim: ganhando.'" };
                    SagaFeedback.Toast(lines[healLineIndex % lines.Length]);
                    healLineIndex++;
                    SetState(State.Heal, 1.9f);
                    break;
                }

                if (decisionTimer <= 0f)
                {
                    decisionTimer = Mathf.Max(0.16f, 0.35f - (Level - 1) * 0.022f);
                    float r = Random.value;
                    bool playerRanged = combat != null && combat.RangedMode;
                    if (Level >= 10 && jumpCooldown <= 0f && r < 0.3f)
                    {
                        // Golpe assinatura: O Final Feliz.
                        SagaFeedback.Toast("Heroi: 'O FINAL FELIZ!'", 2.2f);
                        SagaAudio.Ult();
                        SimpleVFX.SpawnRing(transform.position,
                            new Color(1f, 0.85f, 0.3f, 0.95f), 4.2f, 0.8f);
                        StartJump(player);
                        break;
                    }
                    // Nv.9 Invocacao de Pagina: projetil de papel teleguiado leve.
                    if (Level >= 9 && pageCooldown <= 0f && !pageActive &&
                        dist > 5f && r < 0.5f)
                    {
                        pageCooldown = 7f;
                        SagaFeedback.Toast("Heroi: 'Paginas, lutem comigo!'", 2f);
                        SagaAudio.TauntHeroi();
                        SpawnPageProjectile(player);
                        break;
                    }
                    if (dist > 4.5f && jumpCooldown <= 0f && r < 0.45f) { StartJump(player); break; }
                    if (dist > 3f && dist < 8f && dashCooldown <= 0f && r < 0.4f) { StartDash(); break; }
                    if (playerRanged && blockCooldown <= 0f && r < 0.6f) { StartBlock(); break; }
                    if (dist <= 2.3f && attackCooldown <= 0f)
                    { SetState(State.Telegraph, 0.5f); break; }
                    strafeDir = Random.value < 0.5f ? 1f : -1f;
                    state = r < 0.45f ? State.Strafe : State.Chase;
                    strafeTimer = 0.9f;
                }

                if (state == State.Strafe && dist > 2f && dist < 6f)
                {
                    strafeTimer -= Time.deltaTime;
                    Vector3 side = new Vector3(dirToPlayer.z, 0f, -dirToPlayer.x) * strafeDir;
                    transform.position += side * MoveSpeed * 0.75f * Time.deltaTime;
                    if (strafeTimer <= 0f) state = State.Chase;
                }
                else if (dist > preferredRange)
                {
                    transform.position += dirToPlayer * MoveSpeed * Time.deltaTime;
                }
                else if (dist < preferredRange - 0.55f && fear > 0.12f)
                {
                    // Com medo: mantem distancia do monstro.
                    transform.position -= dirToPlayer * MoveSpeed * (0.55f + fear) * Time.deltaTime;
                }
                break;
            }
        }

        if (rig != null)
        {
            rig.Blocking = state == State.Block;
            rig.Healing = state == State.Heal;
            rig.Staggered = state == State.Stagger;
            rig.Telegraphing = state == State.Telegraph;
            rig.Dead = Defeated;
            rig.Speed01 = state == State.Chase || state == State.Strafe ? 0.75f
                : state == State.Dash || state == State.Roll ? 1f : 0f;
            if (swingTimer > 0f)
            {
                swingTimer -= Time.deltaTime;
                rig.AttackIndex = 0;
                rig.AttackT = 1f - Mathf.Clamp01(swingTimer / 0.34f);
            }
            else rig.AttackIndex = -1;
        }

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -12f, 12f);
        p.z = Mathf.Clamp(p.z, -12f, 12f);
        if (state != State.Jump) p.y = 0f;
        transform.position = p;
    }

    void Face(Vector3 dir, float speed)
    {
        if (dir.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(dir), speed * Time.deltaTime);
    }

    void SwingSword()
    {
        swingTimer = 0.34f;
        SimpleVFX.SpawnRing(transform.position,
            new Color(0.55f, 0.8f, 1f, 0.7f), 2.6f, 0.4f);
    }

    void ResetSword()
    {
        if (swordPivot != null) swordPivot.localRotation = Quaternion.identity;
    }
}
