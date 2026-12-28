using UnityEngine;

/// <summary>
/// Sons 100% procedurais (nenhum arquivo de audio): sintetiza espada,
/// impactos, bloqueio, parry, cura, especial, vitoria e musica ambiente
/// em loop com AudioClip.Create.
/// </summary>
public class SagaAudio : MonoBehaviour
{
    public static SagaAudio Instance { get; private set; }
    AudioSource[] voices;
    int voiceIndex;
    AudioClip swing, hit, heavy, block, parry, hurt, heal, ult, victory, defeat, roll, ui;
    AudioClip[] voiceBlips; // por personagem (SagaStory.Speaker)
    AudioClip gruntVilao, gruntHeroi, laughVilao, screamAldeao, fallGuarda, tauntHeroi;

    void Awake()
    {
        Instance = this;
        voices = new AudioSource[8];
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
        swing = NoiseSweep(0.16f, 1800f, 500f, 0.35f);
        hit = ToneBurst(0.12f, 180f, 70f, 0.8f, true);
        heavy = ToneBurst(0.28f, 120f, 45f, 1f, true);
        block = ToneBurst(0.1f, 900f, 620f, 0.5f, false);
        parry = ToneBurst(0.3f, 1560f, 1560f, 0.55f, false);
        hurt = ToneBurst(0.16f, 320f, 140f, 0.7f, true);
        heal = Arpeggio(new[] { 523f, 659f, 784f, 1046f }, 0.42f, 0.4f);
        ult = NoiseSweep(0.7f, 300f, 3200f, 0.7f);
        victory = Arpeggio(new[] { 392f, 523f, 659f, 784f, 1046f }, 0.9f, 0.55f);
        defeat = Arpeggio(new[] { 392f, 330f, 262f, 196f }, 0.9f, 0.5f);
        roll = NoiseSweep(0.2f, 600f, 240f, 0.22f);
        ui = ToneBurst(0.07f, 880f, 880f, 0.3f, false);
        BuildVoices();

        // Musica ambiente: acorde de conto de fadas em loop, bem baixinho.
        AudioSource music = gameObject.AddComponent<AudioSource>();
        music.clip = AmbientLoop();
        music.loop = true;
        music.volume = 0.16f;
        music.Play();
    }

    void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        AudioSource src = voices[voiceIndex];
        voiceIndex = (voiceIndex + 1) % voices.Length;
        src.clip = clip;
        src.volume = volume;
        src.pitch = pitch * Random.Range(0.94f, 1.06f);
        src.Play();
    }

    public static void Swing() { if (Instance != null) Instance.Play(Instance.swing, 0.7f); }
    public static void Hit() { if (Instance != null) Instance.Play(Instance.hit, 0.9f); }
    public static void Heavy() { if (Instance != null) Instance.Play(Instance.heavy, 1f); }
    public static void Block() { if (Instance != null) Instance.Play(Instance.block, 0.8f); }
    public static void Parry() { if (Instance != null) Instance.Play(Instance.parry, 0.9f); }
    public static void Hurt() { if (Instance != null) Instance.Play(Instance.hurt, 0.8f); }
    public static void Heal() { if (Instance != null) Instance.Play(Instance.heal, 0.9f); }
    public static void Ult() { if (Instance != null) Instance.Play(Instance.ult, 1f); }
    public static void Victory() { if (Instance != null) Instance.Play(Instance.victory, 1f); }
    public static void Defeat() { if (Instance != null) Instance.Play(Instance.defeat, 1f); }
    public static void Roll() { if (Instance != null) Instance.Play(Instance.roll, 0.7f); }
    public static void Ui() { if (Instance != null) Instance.Play(Instance.ui, 0.8f); }

    // ---- Vozes procedurais estilizadas (estilo Animal Crossing/Banjo):
    // silabas sintetizadas com formantes, sem arquivos. Nao e dublagem
    // real: e a "voz" de cada personagem acompanhando o texto. ----
    public static void VoiceBlip(int speaker)
    {
        if (Instance == null || Instance.voiceBlips == null) return;
        int i = Mathf.Clamp(speaker, 0, Instance.voiceBlips.Length - 1);
        Instance.Play(Instance.voiceBlips[i], 0.55f, Random.Range(0.92f, 1.1f));
    }
    public static void GruntVilao() { if (Instance != null) Instance.Play(Instance.gruntVilao, 0.9f); }
    public static void GruntHeroi() { if (Instance != null) Instance.Play(Instance.gruntHeroi, 0.85f); }
    public static void LaughVilao() { if (Instance != null) Instance.Play(Instance.laughVilao, 1f); }
    public static void ScreamAldeao() { if (Instance != null) Instance.Play(Instance.screamAldeao, 0.7f); }
    public static void FallGuarda() { if (Instance != null) Instance.Play(Instance.fallGuarda, 0.9f); }
    public static void TauntHeroi() { if (Instance != null) Instance.Play(Instance.tauntHeroi, 0.9f); }

    // Frequencia fundamental e "vogal" (formantes) de cada personagem:
    // Narrador grave pomposo, Vilao grave rouco, Heroi jovem agudo,
    // Guarda medio, Aldeao agudo assustado, Editora firme, Guardiao
    // cavernoso, Campeao teatral.
    static readonly float[] VoiceF0 = { 95f, 72f, 185f, 130f, 220f, 165f, 82f, 150f };
    static readonly float[] VoiceRough = { 0.05f, 0.4f, 0.05f, 0.15f, 0.1f, 0.08f, 0.3f, 0.12f };

    void BuildVoices()
    {
        voiceBlips = new AudioClip[VoiceF0.Length];
        for (int i = 0; i < VoiceF0.Length; i++)
            voiceBlips[i] = Syllable(VoiceF0[i], 0.09f, VoiceRough[i], 1.15f);
        gruntVilao = Syllable(68f, 0.22f, 0.5f, 0.7f);
        gruntHeroi = Syllable(175f, 0.16f, 0.12f, 0.75f);
        laughVilao = Laugh();
        screamAldeao = Syllable(320f, 0.4f, 0.2f, 1.9f);
        fallGuarda = Syllable(140f, 0.45f, 0.25f, 0.45f);
        tauntHeroi = Syllable(195f, 0.3f, 0.06f, 1.35f);
    }

    // Silaba com harmonicos e dois formantes de vogal ("a"/"o").
    AudioClip Syllable(float f0, float seconds, float rough, float pitchEnd)
    {
        float phase = 0f;
        float formant1 = f0 * 7.5f, formant2 = f0 * 12f;
        return Make("voz", seconds, t =>
        {
            float k = t / seconds;
            float hz = f0 * Mathf.Lerp(1f, pitchEnd, k);
            phase += hz / Rate;
            float env = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
            env = Mathf.Pow(env, 0.7f);
            float v = 0f;
            for (int h = 1; h <= 8; h++)
            {
                float fh = hz * h;
                float amp = 1f / h;
                // Realce perto dos formantes (cor de vogal).
                amp *= 1f + 1.6f * Mathf.Exp(-Mathf.Abs(fh - formant1) / 220f);
                amp *= 1f + 1.1f * Mathf.Exp(-Mathf.Abs(fh - formant2) / 320f);
                v += Mathf.Sin(phase * h * Mathf.PI * 2f) * amp;
            }
            if (rough > 0f)
                v += (Random.value * 2f - 1f) * rough * 0.35f;
            return v * env * 0.16f;
        });
    }

    // Risada do Vilao: quatro silabas graves descendentes.
    AudioClip Laugh()
    {
        float seconds = 0.85f;
        return Make("risada", seconds, t =>
        {
            float syl = t / 0.21f;
            int idx = (int)syl;
            if (idx > 3) return 0f;
            float local = t - idx * 0.21f;
            float f0 = 78f - idx * 7f;
            float env = Mathf.Sin(Mathf.Clamp01(local / 0.19f) * Mathf.PI);
            float v = 0f;
            for (int h = 1; h <= 6; h++)
                v += Mathf.Sin(local * f0 * h * Mathf.PI * 2f) / h;
            v += (Random.value * 2f - 1f) * 0.12f;
            return v * env * 0.2f;
        });
    }

    const int Rate = 22050;

    AudioClip Make(string name, float seconds, System.Func<float, float> sample)
    {
        int count = (int)Mathf.Max(1f, (int)(seconds * Rate));
        float[] data = new float[count];
        for (int i = 0; i < count; i++) data[i] = sample(i / (float)Rate);
        AudioClip clip = AudioClip.Create(name, count, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip ToneBurst(float seconds, float fromHz, float toHz, float amp, bool noisy)
    {
        float phase = 0f;
        return Make("tone", seconds, t =>
        {
            float k = t / seconds;
            float hz = Mathf.Lerp(fromHz, toHz, k);
            phase += hz / Rate;
            float env = Mathf.Pow(1f - k, 1.6f);
            float v = Mathf.Sin(phase * Mathf.PI * 2f);
            if (noisy) v = v * 0.7f + (Random.value * 2f - 1f) * 0.3f * (1f - k);
            return v * env * amp;
        });
    }

    AudioClip NoiseSweep(float seconds, float fromHz, float toHz, float amp)
    {
        float last = 0f;
        return Make("noise", seconds, t =>
        {
            float k = t / seconds;
            float hz = Mathf.Lerp(fromHz, toHz, k);
            float alpha = Mathf.Clamp01(hz / Rate * 6f);
            last += alpha * ((Random.value * 2f - 1f) - last);
            float env = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
            return last * env * amp * 1.6f;
        });
    }

    AudioClip Arpeggio(float[] notes, float seconds, float amp)
    {
        return Make("arp", seconds, t =>
        {
            float v = 0f;
            float step = seconds / notes.Length;
            for (int i = 0; i < notes.Length; i++)
            {
                float local = t - i * step;
                if (local < 0f) continue;
                float env = Mathf.Exp(-local * 6f);
                v += Mathf.Sin(local * notes[i] * Mathf.PI * 2f) * env;
                v += Mathf.Sin(local * notes[i] * 2f * Mathf.PI * 2f) * env * 0.3f;
            }
            return v * amp * 0.7f;
        });
    }

    AudioClip AmbientLoop()
    {
        // Progressao Am - F - C - G em senoides suaves, 8s em loop.
        float[][] chords = {
            new[] { 220f, 261.6f, 329.6f },
            new[] { 174.6f, 220f, 261.6f },
            new[] { 196f, 261.6f, 329.6f },
            new[] { 196f, 246.9f, 293.7f } };
        float seconds = 8f;
        return Make("ambient", seconds, t =>
        {
            int bar = (int)(t / 2f) % 4;
            float local = t - bar * 2f;
            float env = Mathf.Sin(Mathf.Clamp01(local / 2f) * Mathf.PI);
            float v = 0f;
            foreach (float hz in chords[bar])
                v += Mathf.Sin(t * hz * Mathf.PI * 2f) * 0.33f;
            v += Mathf.Sin(t * chords[bar][0] * 0.5f * Mathf.PI * 2f) * 0.4f;
            return v * env * 0.5f;
        });
    }
}
