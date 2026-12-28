using UnityEngine;

/// <summary>
/// Entrada unificada teclado/mouse + controle (gamepad Xbox/PlayStation
/// generico via Input classico). Mapeamento:
///   Anal. esquerdo mover | X/Quadrado combo | Y/Triangulo pesado
///   A/X esquiva | B/Circulo pocao | LB aura Q | RB buff E | RT especial R
///   R3 mira travada | Start pausa/menu | D-pad navega no menu
/// </summary>
public static class SagaInput
{
    public static bool PadConnected
    {
        get
        {
            string[] names = Input.GetJoystickNames();
            foreach (string n in names)
                if (!string.IsNullOrEmpty(n)) return true;
            return false;
        }
    }

    static bool Btn(int i) { return Input.GetKeyDown(KeyCode.JoystickButton0 + i); }

    public static bool AttackDown { get { return Input.GetMouseButtonDown(0) || Btn(2); } }
    public static bool HeavyDown { get { return Input.GetMouseButtonDown(1) || Btn(3); } }
    public static bool DodgeDown
    {
        get
        {
            return Input.GetKeyDown(KeyCode.Space) ||
                   Input.GetKeyDown(KeyCode.LeftShift) || Btn(0);
        }
    }
    public static bool PotionDown { get { return Input.GetKeyDown(KeyCode.V) || Btn(1); } }
    public static bool AuraDown { get { return Input.GetKeyDown(KeyCode.Q) || Btn(4); } }
    public static bool BuffDown { get { return Input.GetKeyDown(KeyCode.E) || Btn(5); } }
    public static bool UltDown { get { return Input.GetKeyDown(KeyCode.R) || Btn(7); } }
    public static bool LockDown
    {
        get
        {
            return Input.GetKeyDown(KeyCode.Tab) ||
                   Input.GetKeyDown(KeyCode.F) || Btn(9);
        }
    }
    public static bool HeavyHeld
    {
        get { return Input.GetMouseButton(1) || Input.GetKey(KeyCode.JoystickButton3); }
    }
    public static bool DashDown
    {
        get { return Input.GetKeyDown(KeyCode.C) || Btn(6); }
    }
    /// <summary>Interagir / reescrever palavra: T ou botao 10 do controle.</summary>
    public static bool InteractDown
    {
        get { return Input.GetKeyDown(KeyCode.T) || Btn(10); }
    }
    public static bool ParryDown
    {
        get { return Input.GetKeyDown(KeyCode.G) || Input.GetMouseButtonDown(2); }
    }
    public static bool PauseDown
    {
        get
        {
            return Input.GetKeyDown(KeyCode.Escape) ||
                   Input.GetKeyDown(KeyCode.P) || Btn(7 + 1);
        }
    }
    public static bool ConfirmDown
    {
        get { return Input.GetKeyDown(KeyCode.Return) || Btn(0); }
    }
    public static bool BackDown
    {
        get { return Input.GetKeyDown(KeyCode.Escape) || Btn(1); }
    }

    // Navegacao de menu com repeticao por eixo (analogico/d-pad).
    static float navCooldown;
    public static int MenuVertical()
    {
        navCooldown -= Time.unscaledDeltaTime;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) return -1;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) return 1;
        float v = Input.GetAxisRaw("Vertical");
        if (navCooldown <= 0f && Mathf.Abs(v) > 0.6f)
        {
            navCooldown = 0.28f;
            return v > 0f ? -1 : 1;
        }
        return 0;
    }
    public static int MenuHorizontal()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) return -1;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) return 1;
        float h = Input.GetAxisRaw("Horizontal");
        if (navCooldown <= 0f && Mathf.Abs(h) > 0.6f)
        {
            navCooldown = 0.28f;
            return h > 0f ? 1 : -1;
        }
        return 0;
    }
}
