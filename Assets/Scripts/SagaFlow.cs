using UnityEngine;

/// <summary>
/// Fluxo do jogo: tela de titulo, pausa (Esc/P) e registro do confronto.
/// No titulo e na pausa, o duelo congela (timeScale 0).
/// </summary>
public class SagaFlow : MonoBehaviour
{
    public enum FlowState { Title, Playing, Paused }
    public static FlowState State { get; private set; } = FlowState.Title;
    public static bool Playing { get { return State == FlowState.Playing; } }

    void Awake()
    {
        State = FlowState.Title;
        Time.timeScale = 0f;
    }

    void Update()
    {
        SagaProgress.TickCombo(Time.unscaledDeltaTime);
        if (State != FlowState.Playing)
        {
            SagaSkins.HandleKeys();
            if (TestHUD.ShowAchievements || TestHUD.ShowHelp)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return))
                { TestHUD.ShowAchievements = false; TestHUD.ShowHelp = false; SagaAudio.Ui(); }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                { TestHUD.MenuIndex = (TestHUD.MenuIndex + 4) % 5; SagaAudio.Ui(); }
                if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                { TestHUD.MenuIndex = (TestHUD.MenuIndex + 1) % 5; SagaAudio.Ui(); }
                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                    TestHUD.AdjustMenuItem(-1);
                if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                    TestHUD.AdjustMenuItem(1);
                if (Input.GetKeyDown(KeyCode.Return))
                    TestHUD.ActivateMenuItem(TestHUD.MenuIndex);
            }
        }
        if (false) { }
        else if (State == FlowState.Playing &&
                 (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
        {
            State = FlowState.Paused;
            Time.timeScale = 0f;
            SagaAudio.Ui();
        }
        else if (State == FlowState.Paused &&
                 (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) ||
                  Input.GetKeyDown(KeyCode.Return)))
        {
            State = FlowState.Playing;
            Time.timeScale = 1f;
            SagaAudio.Ui();
        }
    }

    public static void StartDuel()
    {
        State = FlowState.Playing;
        Time.timeScale = 1f;
        SagaProgress.FightStart = Time.time;
        if (Hero.Instance != null) Hero.Instance.ResetDuel();
        if (VillainController.Instance != null)
            VillainController.Instance.ResetForDuel();
        SagaAudio.Ui();
        SagaFeedback.Toast(
            "Narrador: 'Era uma vez um heroi que sempre vencia. Ate hoje.'", 3.4f);
    }
}
