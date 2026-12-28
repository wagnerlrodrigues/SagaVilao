using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Reflection;

// Pipeline: monta a cena do jogo em batchmode e renderiza um print PNG.
// Uso: Unity -batchmode -quit -executeMethod SagaShot.Capture
public static class SagaShot
{
    static void SagaFlowStartForShot()
    {
        // Forca estado Playing sem depender do menu (reflexao no setter).
        var prop = typeof(SagaFlow).GetProperty("State");
        prop.GetSetMethod(true).Invoke(null,
            new object[] { SagaFlow.FlowState.Playing });
        Time.timeScale = 1f;
    }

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

        // -shotStory 1: objetivo + marcador + dialogo p/ conferir narrativa.
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-shotStory")
            {
                SagaFlowStartForShot();
                SagaStory.SetObjective("Saia pelo portao norte da vila",
                    new Vector3(0f, 0f, -17f));
                var story = boot.GetComponent<SagaStory>();
                if (story != null)
                {
                    typeof(SagaStory).GetMethod("Awake",
                        BindingFlags.NonPublic | BindingFlags.Instance)
                        .Invoke(story, null);
                    typeof(SagaStory).GetMethod("Update",
                        BindingFlags.NonPublic | BindingFlags.Instance)
                        .Invoke(story, null);
                }
            }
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

    // Print em PlayMode (captura OnGUI: dialogo + HUD).
    static int playFrames;
    public static void CapturePlay()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-sagaMode") SagaMode.Current = int.Parse(args[i + 1]);
        PlayerPrefs.SetInt("saga_autostart", 1);
        PlayerPrefs.SetInt("saga_story_cap1_intro", 0);
        PlayerPrefs.Save();
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        playFrames = 0;
        EditorApplication.update += PlayTick;
        EditorApplication.EnterPlaymode();
    }

    static void PlayTick()
    {
        if (!EditorApplication.isPlaying) return;
        playFrames++;
        if (playFrames == 90)
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "shots");
            Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, "play.png"));
            Debug.Log("PLAY_SHOT_OK");
        }
        if (playFrames >= 150)
        {
            EditorApplication.update -= PlayTick;
            EditorApplication.ExitPlaymode();
            EditorApplication.Exit(0);
        }
    }
}
