using _1_Scripts.Infrastructure.Data;
using _1_Scripts.Infrastructure.Logic;
using _1_Scripts.Infrastructure.Services.Input;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _Project.CodeBase.Enemy.Base;
using UnityEngine;
using Zenject;

namespace _1_Scripts.Hero
{
  [RequireComponent(typeof(HeroAnimator), typeof(Collider2D))]
  public class HeroAttack : MonoBehaviour, ISavedProgressReader
  {
    public HeroAnimator Animator;
    public Collider2D HeroCollider;
    public float AttackDistance;

    private IInputService _inputService;

    private static int _layerMask;
    private Collider2D[] _hits = new Collider2D[3];
    private Stats _stats;
    
    [Inject]
    public void Construct(IInputService inputService)
    {
      _inputService = inputService;
    }

    private void Start() => 
      _layerMask = 1 << LayerMask.NameToLayer("Hittable");

    private void Update()
    {
      if(_inputService == null)
        return;
      
      if(_inputService.IsAttackButtonUp() && !Animator.IsAttacking)
        Animator.PlayAttack();
    }

    private void OnAttack()
    {
      PhysicsDebug.DrawDebug(StartPoint() + (transform.right * AttackDistance), _stats.DamageRadius, 1.0f);
      for (int i = 0; i < Hit(); ++i)
      {
        _hits[i].transform.parent.GetComponent<IHealth>().TakeDamage(_stats.Damage);
      }
    }

    private int Hit() =>
      Physics2D.OverlapCircleAll(StartPoint() + (transform.right * AttackDistance) , _stats.DamageRadius, _layerMask).Length;

    private Vector3 StartPoint() =>
      new Vector3(GetCenter(HeroCollider).x,transform.position.y, transform.position.z);

    public void LoadProgress(PlayerProgress progress) => 
      _stats = progress.HeroStats;

    private Vector2 GetCenter(Collider2D heroCollider) =>
      new Vector2(
        heroCollider.transform.position.x + heroCollider.offset.x,
        heroCollider.transform.position.y + heroCollider.offset.y);
  }
}