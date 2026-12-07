using Spine;

public class Surtr : BossBase
{
    private int patternIdx = 1;
    private AnimationState.TrackEntryDelegate onSurtrPatternComplete;
    private AnimationState.TrackEntryEventDelegate onSurtrEvent;
    private float surtrInterval;
    private float surtrIdle = 10f;
    private float swingRadius = 6.3f;

    public override void OnStart()
    {
        base.OnStart();
        timer.StartTimer(interval);
        onSurtrPatternComplete += OnPatternComplete;
        onSurtrEvent += OnEvent;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        onSurtrEvent -= OnEvent;
        onSurtrPatternComplete -= OnPatternComplete;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if(!timer.during)
        {
            ChangePattern(patternIdx++);
            if(patternIdx > 6)
                patternIdx = 1;
        }
    }

    public override void ChangePattern(int index)
    {
        if(index < 3 || index == 6)
        {
            base.ChangePattern(index);
            return;
        }

        timer.FreezeTimer();
        animator.AnimationState.ClearTrack(0);
        
        currentPattern = bossData.patterns[index];
        currentIndex = index;

        var entry = animator.AnimationState.SetAnimation(0, currentPattern.animName, false);

        if(index == 4)
            animator.AnimationState.AddAnimation(0, "CastIdle", true, 0f);

        surtrInterval = index == 4? surtrIdle : 0f;

        isAnimation = true;
        OnChanged(currentPattern.animName);

        entry.Complete += onSurtrPatternComplete;
    }

    protected override void OnEvent(TrackEntry entry, Event e)
    {
        if(e.Data.Name == "Swing")
        {
            if(UnityEngine.Mathf.Abs(player.position.x - controller.transform.position.x) <= swingRadius)
            {
                UnityEngine.Debug.Log("swing Hit");

                targetPlayer.TakeDamage(20);
            }
        }
    }

    private void OnPatternComplete(TrackEntry entry)
    {
        timer.StartTimer(surtrInterval);
        isAnimation = false;
        surtrInterval = 0f;
        entry.Complete -= OnPatternComplete;
    }
}