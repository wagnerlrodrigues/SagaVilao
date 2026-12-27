using UnityEngine;

/// <summary>Numeros de dano flutuantes (pool de TextMesh).</summary>
public class DamageNumbers : MonoBehaviour
{
    public static DamageNumbers Instance { get; private set; }
    TextMesh[] pool;
    float[] life;
    Vector3[] vel;
    int index;

    void Awake()
    {
        Instance = this;
        pool = new TextMesh[24];
        life = new float[24];
        vel = new Vector3[24];
        for (int i = 0; i < pool.Length; i++)
        {
            var go = new GameObject("DanoFlutuante" + i);
            go.transform.SetParent(transform, false);
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.fontSize = 72;
            tm.characterSize = 0.11f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.fontStyle = FontStyle.Bold;
            go.SetActive(false);
            pool[i] = tm;
        }
    }

    public static void Show(Vector3 pos, float amount, bool crit, bool playerHurt)
    {
        if (Instance == null) return;
        Instance.Spawn(pos, amount, crit, playerHurt);
    }

    void Spawn(Vector3 pos, float amount, bool crit, bool playerHurt)
    {
        TextMesh tm = pool[index];
        int i = index;
        index = (index + 1) % pool.Length;
        tm.text = Mathf.RoundToInt(amount).ToString();
        tm.color = playerHurt ? new Color(1f, 0.42f, 0.42f)
            : crit ? new Color(1f, 0.82f, 0.25f) : Color.white;
        tm.characterSize = crit ? 0.17f : 0.11f;
        tm.gameObject.SetActive(true);
        tm.transform.position = pos + Vector3.up * 2.2f +
            new Vector3(Random.Range(-0.4f, 0.4f), 0f, Random.Range(-0.4f, 0.4f));
        vel[i] = Vector3.up * (crit ? 2.4f : 1.8f);
        life[i] = 0.85f;
    }

    void Update()
    {
        Camera cam = Camera.main;
        for (int i = 0; i < pool.Length; i++)
        {
            if (life[i] <= 0f) continue;
            life[i] -= Time.deltaTime;
            if (life[i] <= 0f) { pool[i].gameObject.SetActive(false); continue; }
            pool[i].transform.position += vel[i] * Time.deltaTime;
            vel[i] *= 1f - Time.deltaTime * 2.2f;
            if (cam != null)
                pool[i].transform.rotation = cam.transform.rotation;
            Color c = pool[i].color;
            c.a = Mathf.Clamp01(life[i] / 0.35f);
            pool[i].color = c;
        }
    }
}
