using System;
using UnityEngine;

public class FrameTimeSampler : MonoBehaviour
{
    const float WindowSeconds = 10f;
    readonly float[] samples = new float[4096];
    int count;
    float elapsed;
    int wave;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!Debug.isDebugBuild) return;
        var host = new GameObject(nameof(FrameTimeSampler));
        DontDestroyOnLoad(host);
        host.AddComponent<FrameTimeSampler>();
    }

    void LateUpdate()
    {
        var lane = GreyboxLane.Instance;
        if (lane == null || !lane.Playing || !Application.isFocused)
        {
            wave = 0;
            ResetWindow();
            return;
        }

        // Drop the interval that crosses a scene, wave or pause boundary.
        if (wave != lane.Wave)
        {
            wave = lane.Wave;
            ResetWindow();
            return;
        }

        float delta = Time.unscaledDeltaTime;
        if (delta <= 0) return;
        samples[count++] = delta * 1000f;
        elapsed += delta;
        if (elapsed < WindowSeconds && count < samples.Length) return;

        Array.Sort(samples, 0, count);
        float p99 = samples[Mathf.CeilToInt(0.99f * count) - 1];
        Debug.Log(FormattableString.Invariant(
            $"[FT] wave={wave} frames={count} seconds={elapsed:F2} avg={1000f * elapsed / count:F2} ms p99={p99:F2} ms"));
        ResetWindow();
    }

    void OnApplicationPause(bool paused) => wave = 0;
    void OnApplicationFocus(bool focused) => wave = 0;

    void ResetWindow()
    {
        count = 0;
        elapsed = 0;
    }
}
