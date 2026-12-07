using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;


public class BossController : MonoBehaviour
{
    [SerializeField] private BossSO bossData;
    [SerializeField] private Image  bossBar;
    [SerializeField] private Rigidbody2D rigid;
    [SerializeField] private SkeletonAnimation animator;
    [SerializeField] private Transform player;
    private BossBase boss;

    private void Awake()
    {
        boss = BossBaseActivator.CreateBoss(bossData);
        boss.bossData = bossData;
        boss.OnStart(this, animator, player);
    }

    private void Update()
    {
        boss.OnUpdate();
    }

    private void OnDestroy()
    {
        boss.OnDestroy();
    }
}