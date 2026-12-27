using UnityEngine;

/// <summary>Camera isometrica de angulo fixo seguindo o Vilao.</summary>
public class IsoCameraFollow : MonoBehaviour
{
    public Transform Target;
    public Vector3 Offset = new Vector3(12.5f, 14.5f, 12.5f);
    public float SmoothTime = 0.18f;

    Vector3 velocity;

    void LateUpdate()
    {
        if (Target == null)
        {
            GameObject vilao = GameObject.Find("Vilao");
            if (vilao != null) Target = vilao.transform;
            else return;
        }
        float zoom = 1f;
        if (Hero.Instance != null)
        {
            float dist = Vector3.Distance(Target.position, Hero.Instance.transform.position);
            zoom = Mathf.Clamp(0.82f + dist * 0.035f, 0.82f, 1.2f);
        }
        Vector3 focus = Target.position;
        if (Hero.Instance != null && VillainController.Instance != null &&
            VillainController.Instance.LockOn)
            focus = Vector3.Lerp(Target.position, Hero.Instance.transform.position, 0.22f);
        Vector3 want = focus + Offset * zoom;
        transform.position = Vector3.SmoothDamp(transform.position, want, ref velocity, SmoothTime);
        if (SagaFeedback.Instance != null)
            transform.position += SagaFeedback.Instance.ConsumeShakeOffset();
        transform.LookAt(focus + Vector3.up * 0.8f);
    }
}
