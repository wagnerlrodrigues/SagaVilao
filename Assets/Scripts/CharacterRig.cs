using UnityEngine;

/// <summary>
/// Animacao procedural dos bonecos: corpo, membros, cabeca, cauda,
/// asas e capa se movem por codigo (idle, andar, atacar, bloquear,
/// curar, cambalear, cair). Os drivers (Vilao/Heroi) so informam o
/// estado; o rig cuida do movimento de cada parte.
/// </summary>
public class CharacterRig : MonoBehaviour
{
    public Transform Hips;
    public Transform Torso;
    public Transform Head;
    public Transform ArmL;
    public Transform ArmR;
    public Transform LegL;
    public Transform LegR;
    public Transform Tail;
    public Transform WingL;
    public Transform WingR;
    public Transform Cape;

    // Estado informado pelos drivers.
    public float Speed01;          // 0 parado, 1 correndo
    public int AttackIndex = -1;   // -1 nenhum, 0-3 combo, 4 pesado
    public float AttackT;          // 0..1 progresso do golpe
    public bool Blocking;
    public bool Healing;
    public bool Staggered;
    public bool Telegraphing;
    public bool Dead;

    float phase;
    Vector3 hipsBase;
    float deadT;

    public static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    void Awake()
    {
        if (Hips != null) hipsBase = Hips.localPosition;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        phase += dt * (3.2f + Speed01 * 7.5f);
        float walk = Mathf.Sin(phase);
        float walkOpp = Mathf.Sin(phase + Mathf.PI);
        float breathe = Mathf.Sin(Time.time * 2.1f) * 0.5f + 0.5f;

        if (Dead)
        {
            deadT = Mathf.Min(1f, deadT + dt * 1.6f);
            if (Hips != null)
            {
                Hips.localRotation = Quaternion.Euler(-82f * deadT, 0f, 12f * deadT);
                Hips.localPosition = hipsBase + Vector3.down * 0.55f * deadT;
            }
            SetRot(ArmL, -30f, 0f, 55f);
            SetRot(ArmR, -20f, 0f, -70f);
            return;
        }
        deadT = 0f;

        // Quadril: balanco e respiro.
        if (Hips != null)
        {
            float bob = Mathf.Abs(Mathf.Sin(phase)) * 0.09f * Speed01 +
                        breathe * 0.025f;
            float crouch = Blocking ? -0.14f : Staggered ? -0.1f : 0f;
            Hips.localPosition = hipsBase + Vector3.up * (bob + crouch);
            float sway = walk * 6f * Speed01;
            float staggerWobble = Staggered ? Mathf.Sin(Time.time * 13f) * 9f : 0f;
            Hips.localRotation = Quaternion.Euler(
                Speed01 * 7f + staggerWobble * 0.4f, sway * 0.6f, staggerWobble);
        }

        // Tronco: inclinacao e torcao do golpe.
        float torsoPitch = Speed01 * 9f + (Blocking ? 12f : 0f);
        float torsoYaw = walk * 7f * Speed01;
        if (AttackIndex >= 0)
        {
            float t = AttackT;
            float sweep = Mathf.Sin(t * Mathf.PI);
            if (AttackIndex == 0) torsoYaw += -42f * sweep;
            else if (AttackIndex == 1) torsoYaw += 42f * sweep;
            else torsoPitch += 34f * sweep; // vertical / pesado: mergulha
        }
        if (Telegraphing) torsoPitch -= 14f; // arma o golpe para tras
        SetRot(Torso, torsoPitch, torsoYaw, 0f);

        // Cabeca acompanha com atraso charmoso.
        float headPitch = -torsoPitch * 0.55f + (Healing ? -26f : 0f) +
                          Mathf.Sin(phase * 2f) * 2.5f * Speed01;
        SetRot(Head, headPitch, -torsoYaw * 0.5f,
            Staggered ? Mathf.Sin(Time.time * 11f) * 10f : 0f);

        // Pernas.
        float legSwing = 40f * Speed01;
        SetRot(LegL, walk * legSwing, 0f, 3f);
        SetRot(LegR, walkOpp * legSwing, 0f, -3f);

        // Bracos.
        float armSwing = 32f * Speed01;
        float armLPitch = walkOpp * armSwing + 4f;
        float armRPitch = walk * armSwing + 4f;
        float armLYaw = 0f, armRYaw = 0f;
        float armLZ = 14f, armRZ = -14f;

        if (Blocking)
        {
            armLPitch = -78f; armLZ = 6f;      // escudo na frente
            armRPitch = 26f;                    // espada recuada
        }
        if (Healing)
        {
            armRPitch = -118f; armRZ = -30f;    // gole ate a boca
            armLPitch = -30f;
        }
        if (Telegraphing)
        {
            armRPitch = -128f; armRZ = -38f;    // espada erguida
        }
        if (Staggered)
        {
            armLPitch = -55f + Mathf.Sin(Time.time * 15f) * 24f;
            armRPitch = -55f + Mathf.Cos(Time.time * 14f) * 24f;
            armLZ = 52f; armRZ = -52f;
        }
        if (AttackIndex >= 0)
        {
            float t = AttackT;
            float wind = t < 0.3f ? t / 0.3f : 1f - (t - 0.3f) / 0.7f;
            switch (AttackIndex)
            {
                case 0: // lua esquerda -> direita
                    armRYaw = Mathf.Lerp(-95f, 85f, EaseOut(t));
                    armRPitch = -72f;
                    armLPitch = 38f * wind;
                    break;
                case 1: // lua direita -> esquerda
                    armRYaw = Mathf.Lerp(95f, -85f, EaseOut(t));
                    armRPitch = -72f;
                    armLPitch = 38f * wind;
                    break;
                case 2: // vertical
                    armRPitch = Mathf.Lerp(-150f, 28f, EaseOut(t));
                    armLPitch = -44f * wind;
                    break;
                default: // pesado / investida: mergulho total
                    armRPitch = Mathf.Lerp(-165f, 42f, EaseOut(t));
                    armLPitch = 55f * wind;
                    armRZ = -26f;
                    break;
            }
        }
        SetRot(ArmL, armLPitch, armLYaw, armLZ);
        SetRot(ArmR, armRPitch, armRYaw, armRZ);

        // Cauda, asas e capa: vida propria.
        if (Tail != null)
            Tail.localRotation = Quaternion.Euler(
                -18f + Mathf.Sin(Time.time * 2.4f) * 9f,
                Mathf.Sin(Time.time * 1.9f) * 16f, 0f);
        float flap = Mathf.Sin(Time.time * (AttackIndex >= 0 ? 9f : 2.6f)) *
                     (AttackIndex >= 0 ? 26f : 9f);
        SetRot(WingL, 0f, 18f, 32f + flap);
        SetRot(WingR, 0f, -18f, -32f - flap);
        if (Cape != null)
            Cape.localRotation = Quaternion.Euler(
                10f + Speed01 * 16f + Mathf.Sin(Time.time * 3.1f) * 6f, 0f,
                Mathf.Sin(Time.time * 2.3f) * 4f);
    }

    static float EaseOut(float t)
    {
        t = Mathf.Clamp01(t);
        return 1f - (1f - t) * (1f - t);
    }

    static void SetRot(Transform tr, float pitch, float yaw, float roll)
    {
        if (tr != null) tr.localRotation = Quaternion.Euler(pitch, yaw, roll);
    }
}
