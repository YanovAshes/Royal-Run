using System;
using UnityEngine;

public enum HitType
{
    Normal = 0,
    Knockable = 1,
    Slow = 2,

    // Õÿ’π
}

[Serializable]
public class HitInfo
{
    public HitType type;
    public string animatorTrigger;
    public float stunTime;
    public float slowPercent;

    public HitInfo(HitType type, string animatorTrigger, float stunTime = 0f, float slowPercent = 0f)
    {
        this.type = type;
        this.animatorTrigger = animatorTrigger;
        this.stunTime = stunTime;
        this.slowPercent = slowPercent;
    }
}
