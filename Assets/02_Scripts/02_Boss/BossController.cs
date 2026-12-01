using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;


public class BossController : MonoBehaviour
{
    [SerializeField] private BossSO bossData;
    [SerializeField] private Image  bossBar;
    [SerializeField] private Rigidbody2D rigid;
    [SerializeField] private SkeletonAnimation animator;
    private BossBase boss;

    private void Awake()
    {
        boss = BossBaseActivator.CreateBoss(bossData);
        boss.bossData = bossData;
        boss.OnStart();
    }

    private void Update()
    {
        boss.OnUpdate();
    }
}