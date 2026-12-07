using System;
using Spine;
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

    protected UnityEngine.Transform player;
    protected IDamageable targetPlayer;
    
    private Random rng = new Random();
    private AnimationState.TrackEntryDelegate onInterval;
    private AnimationState.TrackEntryEventDelegate onEvent;

    public virtual void OnHurt(int damage)
    {
        
    }

    public void OnStart(BossController controller, SkeletonAnimation animator, UnityEngine.Transform player)
    {
        this.animator = animator;
        this.controller = controller;
        this.player = player;
        if(player.TryGetComponent(out IDamageable target))
            targetPlayer = target;
        OnStart();
    }

    public virtual void OnStart()
    {
        ChangePattern(0);
        onInterval += OnInterval;
        onEvent += OnEvent;
    }

    public virtual void OnUpdate()
    {
        timer.RunTimer();
    }

    public virtual void OnDestroy()
    {
        onInterval -= OnInterval;
        onEvent -= OnEvent;
    }

    public virtual void OnDie()
    {
        
    }

    public virtual void ChangePattern(int index)
    {
        animator.AnimationState.ClearTrack(0);
        if(index == 0)
        {
            ChangeIdle();
            return;
        }
        if(isAnimation)
            return;
        
        timer.FreezeTimer();

        currentPattern = bossData.patterns[index];
        currentIndex = index;

        var entry = animator.AnimationState.SetAnimation(0, currentPattern.animName, false);
        animator.AnimationState.AddAnimation(0, "Idle", true, 0f);

        isAnimation = true;
        OnChanged(currentPattern.animName);

        entry.Complete += onInterval;
        entry.Event += onEvent;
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

    private void OnInterval(TrackEntry entry)
    {
        timer.StartTimer(interval);
        isAnimation = false;
        entry.Complete -= onInterval;
    }

    protected virtual void OnEvent(TrackEntry entry, Event e)
    {
        entry.Event -= onEvent;
    }
}