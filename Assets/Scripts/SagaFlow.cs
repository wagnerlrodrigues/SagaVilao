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
        if (PlayerPrefs.GetInt("saga_autostart", 0) == 1)
        {
            PlayerPrefs.SetInt("saga_autostart", 0);
            PlayerPrefs.Save();
            State = FlowState.Playing;
            Time.timeScale = 1f;
        }
        else
        {
            State = FlowState.Title;
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        SagaProgress.TickCombo(Time.unscaledDeltaTime);
        if (SagaStory.Active) return; // dialogo manda no fluxo
        if (State != FlowState.Playing)
        {
            SagaSkins.HandleKeys();
            if (TestHUD.ShowEnding)
            {
                string[] names = { "REESCREVER", "APAGAR", "LIBERTAR" };
                KeyCode[] ek = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3 };
                for (int i = 0; i < 3; i++)
                    if (Input.GetKeyDown(ek[i]))
                    {
                        PlayerPrefs.SetString("saga_ending", names[i]);
                        PlayerPrefs.Save();
                        TestHUD.ShowEnding = false;
                        SagaAudio.Victory();
                        SagaFeedback.Toast("Final escolhido: " + names[i] +
                            ". A historia continua no modo desafio.", 4f);
                    }
            }
            else if (TestHUD.ShowAchievements || TestHUD.ShowHelp ||
                     TestHUD.ShowShop || TestHUD.ShowRecord)
            {
                if (SagaInput.BackDown || SagaInput.ConfirmDown)
                { TestHUD.ShowAchievements = false; TestHUD.ShowHelp = false;
                  TestHUD.ShowShop = false; TestHUD.ShowRecord = false; SagaAudio.Ui(); }
            }
            else
            {
                int mv = SagaInput.MenuVertical();
                if (mv != 0)
                { TestHUD.MenuIndex = (TestHUD.MenuIndex + mv + 12) % 12; SagaAudio.Ui(); }
                int mh = SagaInput.MenuHorizontal();
                if (mh != 0) TestHUD.AdjustMenuItem(mh);
                if (SagaInput.ConfirmDown)
                    TestHUD.ActivateMenuItem(TestHUD.MenuIndex);
            }
        }
        if (false) { }
        else if (State == FlowState.Playing &&
                 (SagaInput.PauseDown))
        {
            State = FlowState.Paused;
            Time.timeScale = 0f;
            SagaAudio.Ui();
        }
        else if (State == FlowState.Paused &&
                 (SagaInput.PauseDown || SagaInput.ConfirmDown))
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
        SagaStory.SetObjective("Derrote o Heroi - ele volta mais esperto a cada derrota",
            Hero.Instance != null ? Hero.Instance.transform.position : Vector3.zero);
        SagaScript.HeroReturn(SagaProgress.HeroLevel, null);
    }
}
