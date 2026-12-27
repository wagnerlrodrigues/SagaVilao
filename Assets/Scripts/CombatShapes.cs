using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deteccao geometrica de acertos (posicao/angulo/distancia),
/// sem depender de colisao da lamina. Formas reutilizaveis:
/// cone, circulo ao redor, retangulo a frente e circulo distante.
/// </summary>
public static class CombatShapes
{
    public static bool InCone(Vector3 origin, Vector3 forward, Vector3 point, float range, float angleDegrees)
    {
        Vector3 to = point - origin; to.y = 0f;
        if (to.magnitude > range) return false;
        if (to.sqrMagnitude < 0.0001f) return true;
        Vector3 f = forward; f.y = 0f; f.Normalize();
        return Vector3.Angle(f, to.normalized) <= angleDegrees * 0.5f;
    }

    public static bool InCircle(Vector3 center, Vector3 point, float radius)
    {
        Vector3 d = point - center; d.y = 0f;
        return d.magnitude <= radius;
    }

    public static bool InRectangle(Vector3 origin, Vector3 forward, Vector3 point, float length, float width)
    {
        Vector3 f = forward; f.y = 0f; f.Normalize();
        Vector3 right = new Vector3(f.z, 0f, -f.x);
        Vector3 to = point - origin; to.y = 0f;
        float along = Vector3.Dot(to, f);
        float side = Mathf.Abs(Vector3.Dot(to, right));
        return along >= 0f && along <= length && side <= width * 0.5f;
    }

    public static bool InDistantCircle(Vector3 origin, Vector3 forward, Vector3 point, float distance, float radius)
    {
        Vector3 f = forward; f.y = 0f; f.Normalize();
        return InCircle(origin + f * distance, point, radius);
    }

    public static List<Enemy> EnemiesInCone(Vector3 origin, Vector3 forward, float range, float angleDegrees)
    {
        var result = new List<Enemy>();
        foreach (Enemy e in Enemy.All)
            if (e != null && e.IsAlive && InCone(origin, forward, e.transform.position, range, angleDegrees))
                result.Add(e);
        return result;
    }

    public static List<Enemy> EnemiesInCircle(Vector3 center, float radius)
    {
        var result = new List<Enemy>();
        foreach (Enemy e in Enemy.All)
            if (e != null && e.IsAlive && InCircle(center, e.transform.position, radius))
                result.Add(e);
        return result;
    }
}
