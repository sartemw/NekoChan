using System;
using Infrastructure.Logic;
using UnityEngine;

namespace Hero
{
  public class HeroAnimator : MonoBehaviour, IAnimationStateReader
  {
    [SerializeField] private HeroMove _heroMove;
    [SerializeField] public Animator _animator;

    private static readonly int AttackHash = Animator.StringToHash("AttackNormal");
    private static readonly int MoveHash = Animator.StringToHash("Move");
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int FallHash = Animator.StringToHash("Fall");
    private static readonly int TurnHash = Animator.StringToHash("Turn");

    public event Action<AnimatorState> StateEntered;
    public event Action<AnimatorState> StateExited;

    private void Start()
    {
      StateEntered += OnStateEntered;
      StateExited += OnStateExited;
    }

    private void OnEnable()
    {
      StateEntered -= OnStateEntered;
      StateExited -= OnStateExited;
    }

    private void OnStateEntered(AnimatorState state)
    {
      if (state == AnimatorState.Idle)
      {
      }
    }

    private void OnStateExited(AnimatorState state)
    {
      if (state == AnimatorState.Idle)
      {
      }
    }

    public AnimatorState State { get; private set; }
    public bool IsAttacking
    {
      get { return State == AnimatorState.Attack; }
    }
    
    public void Update()
    {
      _animator.SetFloat(MoveHash, Math.Abs(_heroMove.MovementVector.x));
    }

    public void PlayHit() => 
      _animator.SetTrigger(HitHash);

    public void PlayAttack() => 
      _animator.SetTrigger(AttackHash);

    public void PlayDeath() => 
      _animator.SetTrigger(DieHash);
    
    public void PlayTurn() => 
      _animator.SetTrigger(TurnHash);

    public void PlayJump() => 
      _animator.SetTrigger(JumpHash);
    
    public void PlayFall() => 
      _animator.SetTrigger(FallHash);
    
    public void PlayIdle() => 
      _animator.SetTrigger(IdleHash);
    
    public void EnteredState(int stateHash)
    {
      State = StateFor(stateHash);
      StateEntered?.Invoke(State);
    }

    public void ExitedState(int stateHash)
    {
      StateExited?.Invoke(StateFor(stateHash));
    }

    private AnimatorState StateFor(int stateHash)
    {
      AnimatorState state;
      if (stateHash == IdleHash)
      {
        state = AnimatorState.Idle;
      }
      else if (stateHash == AttackHash)
      {
        state = AnimatorState.Attack;
      }
      else if (stateHash == MoveHash)
      {
        state = AnimatorState.Move;
      }
      else if (stateHash == DieHash)
      {
        state = AnimatorState.Died;
      }
      else if (stateHash == JumpHash)
      {
        state = AnimatorState.JumpHash;
      }
      else if (stateHash == FallHash)
      {
        state = AnimatorState.FallHash;
      }
      else
      {
        state = AnimatorState.Unknown;
      }

      return state;
    }
  }
}