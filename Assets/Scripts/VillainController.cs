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
        spawnPos = transform.position;
        Transform body = transform.Find("Body");
        if (body != null)
        {
            bodyRenderer = body.GetComponent<Renderer>();
            if (bodyRenderer != null) baseColor = bodyRenderer.material.color;
        }
    }

    public void TakeDamage(float amount)
    {
        if (Health <= 0f) return;
        Health -= amount;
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

        Vector3 move = Vector3.zero;
        if (!ControlLocked)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 fwd = cam.forward; fwd.y = 0f; fwd.Normalize();
            Vector3 right = cam.right; right.y = 0f; right.Normalize();
            move = (right * h + fwd * v);
            if (move.sqrMagnitude > 1f) move.Normalize();
            move *= MoveSpeed;

            AimAtMouse();
        }

        if (cc.isGrounded) verticalVelocity = -1f;
        else verticalVelocity -= Gravity * Time.deltaTime;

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
