public class Surtr : BossBase
{
    public override void OnStart()
    {
        base.OnStart();
        controller.transform.position = bossData.right;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}