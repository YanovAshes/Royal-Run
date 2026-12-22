using UnityEngine;

public class Cooldown
{
    public float Duration { get; set; }
    private float nextReadyTime;

    public Cooldown(float duration)
    {
        Duration = duration;
    }

    public bool IsReady => Time.time >= nextReadyTime;
    public float Remaining => Mathf.Max(0f, nextReadyTime - Time.time);

    /// <summary>就绪则消耗一次冷却并返回 true，否则返回 false。</summary>
    public bool TryUse()
    {
        if (!IsReady) return false;
        nextReadyTime = Time.time + Duration;
        return true;
    }

    /// <summary>强制开始冷却（比如受击以外的来源触发）。</summary>
    public void Trigger()
    {
        nextReadyTime = Time.time + Duration;
    }

    public void Reset()
    {
        nextReadyTime = 0f;
    }
}