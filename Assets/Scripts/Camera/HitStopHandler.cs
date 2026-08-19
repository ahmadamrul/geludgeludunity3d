using System.Collections;
using UnityEngine;

public class HitStopHandler : MonoBehaviour
{
    public static HitStopHandler Instance;

    private Coroutine running;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public void Stop(float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(DoStop(duration));
    }

    private IEnumerator DoStop(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration); // WAJIB Realtime
        Time.timeScale = 1f;
        running = null;
    }
    float GetHitStop(AttackType type)
    {
        switch (type)
        {
            case AttackType.combo1: return 0.04f;
            case AttackType.combo2: return 0.05f;
            case AttackType.combo3: return 0.06f;
            case AttackType.combo4: return 0.065f;  // finisher paling "nyangkut"
            default: return 0.05f;
        }
    }
    public void Stop(AttackType type)
    {
        Stop(GetHitStop(type));
        //Debug.Log($"HitStop for {type} with duration {GetHitStop(type)} seconds.");
    }
    public void SlowMotion(float scale, float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(DoSlowMo(scale, duration));
    }
    private IEnumerator DoSlowMo(float scale, float duration)
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        running = null;
    }
}
