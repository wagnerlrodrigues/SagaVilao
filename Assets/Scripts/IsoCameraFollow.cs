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
        Vector3 want = Target.position + Offset;
        transform.position = Vector3.SmoothDamp(transform.position, want, ref velocity, SmoothTime);
        if (SagaFeedback.Instance != null)
            transform.position += SagaFeedback.Instance.ConsumeShakeOffset();
        transform.LookAt(Target.position + Vector3.up * 0.8f);
    }
}
