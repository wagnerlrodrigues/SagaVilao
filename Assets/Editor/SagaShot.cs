using UnityEngine;
using UnityEditor;
using System.IO;
using System.Reflection;

// Pipeline: monta a cena do jogo em batchmode e renderiza um print PNG.
// Uso: Unity -batchmode -quit -executeMethod SagaShot.Capture
public static class SagaShot
{
    public static void Capture()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-sagaMode") SagaMode.Current = int.Parse(args[i + 1]);
        var boot = new GameObject("SagaBootstrap");
        var comp = boot.AddComponent<SagaBootstrap>();
        // Awake nao roda sozinho em edit mode: chama na mao.
        typeof(SagaBootstrap)
            .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(comp, null);

        // Luz de estudio para o print (a evolucao da arena pode estar escura).
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.62f);
        var sun = new GameObject("ShotSun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

        Camera cam = Camera.main;
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-shotOverview" && cam != null)
            {
                cam.transform.position = new Vector3(26f, 34f, -26f);
                cam.transform.LookAt(new Vector3(0f, 0f, 4f));
                var f = cam.GetComponent<IsoCameraFollow>();
                if (f != null) f.enabled = false;
            }
        if (cam == null) { Debug.LogError("SHOT_FAIL sem camera"); return; }

        int w = 1280, h = 800;
        var rt = new RenderTexture(w, h, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        cam.targetTexture = null;

        string dir = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "shots");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "shot.png");
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Debug.Log("SHOT_OK " + path);
    }
}
