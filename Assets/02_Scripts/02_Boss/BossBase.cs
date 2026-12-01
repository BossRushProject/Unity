using System;
using Spine.Unity;

public class BossBase
{
    public BossController controller;
    public BossSO bossData;
    public BossPatternSO currentPattern;
    public SkeletonAnimation animator;
    public bool isAnimation;
    public int currentIndex;
    public float interval = 3.5f;
    public Timer timer = new Timer();
    
    private Random rng = new Random();

    public virtual void OnHurt(int damage)
    {
        
    }

    public virtual void OnStart()
    {
        ChangePattern(0);
    }

    public virtual void OnUpdate()
    {
        timer.RunTimer();
    }

    public virtual void OnDie()
    {
        
    }

    public void ChangePattern(int index)
    {
        if(index == 0)
        {
            ChangeIdle();
            return;
        }
        
        currentPattern = bossData.patterns[index];
        currentIndex = index;

        var entry = animator.AnimationState.SetAnimation(0, currentPattern.animName, false);
        animator.AnimationState.AddAnimation(0, "Idle", true, 0f);

        isAnimation = true;
        OnChanged(currentPattern.animName);

        entry.Complete += (trackEntry) => 
        {
            timer.StartTimer(interval); 
            isAnimation = false;
        };

        entry.Interrupt += (trackEntry) => 
        {
            timer.StartTimer(interval);
            isAnimation = false;
        };
    }

    public void ChangeIdle()
    {
        animator.AnimationState.AddAnimation(0, "Idle", true, 0f);

        timer.StartTimer(interval);
        isAnimation = false;
    }

    protected BossPatternSO RandPattern(BossSO data)
    {
        int rand = rng.Next(0, data.TotalWeight);

        for(int i = 0; i < data.patterns.Count; i++)
        {
            rand -= data.patterns[i].weight;

            if(rand < 0)
                return data.patterns[i];
        }

        return null;
    }

    protected virtual void OnChanged(string animName)
    {
        
    }
}