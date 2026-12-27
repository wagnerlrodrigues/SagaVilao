using System.Collections;
using UnityEngine;

/// <summary>
/// Game feel central: hit-stop, tremor de camera e falas na tela (toast).
/// </summary>
public class SagaFeedback : MonoBehaviour
{
    public static SagaFeedback Instance { get; private set; }
    public static string ToastText = "";
    public static float ToastUntil = -1f;

    float shakeAmount;
    bool hitStopping;

    void Awake() { Instance = this; }

    public static void Toast(string text, float seconds = 2.6f)
    {
        ToastText = text;
        ToastUntil = Time.time + seconds;
    }

    public static void HitStop(float realSeconds = 0.05f)
    {
        if (Instance != null && !Instance.hitStopping)
            Instance.StartCoroutine(Instance.HitStopRoutine(realSeconds));
    }

    IEnumerator HitStopRoutine(float realSeconds)
    {
        hitStopping = true;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(realSeconds);
        Time.timeScale = 1f;
        hitStopping = false;
    }

    public static void SlowMo(float scale = 0.25f, float realSeconds = 0.45f)
    {
        if (Instance != null && !Instance.hitStopping)
            Instance.StartCoroutine(Instance.SlowMoRoutine(scale, realSeconds));
    }
    IEnumerator SlowMoRoutine(float scale, float realSeconds)
    {
        hitStopping = true;
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(realSeconds);
        if (SagaFlow.Playing) Time.timeScale = 1f;
        hitStopping = false;
    }

    public static void Shake(float amount)
    {
        if (Instance != null)
            Instance.shakeAmount = Mathf.Max(Instance.shakeAmount, amount);
    }

    /// <summary>Deslocamento de tremor consumido pela camera a cada frame.</summary>
    public Vector3 ConsumeShakeOffset()
    {
        if (shakeAmount <= 0.001f) return Vector3.zero;
        Vector3 offset = new Vector3(
            (Random.value - 0.5f) * 2f * shakeAmount,
            (Random.value - 0.5f) * 2f * shakeAmount,
            0f);
        shakeAmount = Mathf.Lerp(shakeAmount, 0f, 9f * Time.deltaTime);
        return offset;
    }
}
