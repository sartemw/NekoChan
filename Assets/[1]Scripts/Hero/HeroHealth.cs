using System;
using _1_Scripts.Infrastructure.Data;
using _1_Scripts.Infrastructure.Logic;
using _1_Scripts.Infrastructure.Services.Audio;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.States;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _1_Scripts.Hero
{
  public class HeroHealth : MonoBehaviour, ISavedProgress, IHealth
  { 
    public HeroAnimator Animator; 
    private State _state;
    private IGameStateMachine _stateMachine;
    private IAudioService _audioService;

    public event Action HealthChanged;

    public void Construct(IGameStateMachine stateMachine, IAudioService audioService)
    {
      _audioService = audioService;
      _stateMachine = stateMachine;
    }

    public float Current
    {
      get => _state.CurrentHP;
      set
      {
        if (value != _state.CurrentHP)
        {
          _state.CurrentHP = value;
          
          HealthChanged?.Invoke();
        }
      }
    }

    public float Max
     {
       get => _state.MaxHP;
       set => _state.MaxHP = value;
     }


    public void LoadProgress(PlayerProgress progress)
     {
       _state = progress.HeroState;
       HealthChanged?.Invoke();
     }

     public void UpdateProgress(PlayerProgress progress)
     {
       progress.HeroState.CurrentHP = Current;
       progress.HeroState.MaxHP = Max;
     }

     public void TakeDamage(float damage)
     {
       if(Current <= 0)
         return;
       
       Current -= damage;
       Animator.PlayHit();
     }

     public void OutOfBorders()
     {
       _audioService.PlayLoseLevel();
       _stateMachine.Enter<RestartLevelState, string>(SceneManager.GetActiveScene().name);
     }
  }
}