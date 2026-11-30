using UnityEngine;

namespace Infrastructure.Services.Input
{
  public interface IInputService : IService
  {
    Vector2 Axis { get; }

    bool IsAttackButtonUp();
    
    public void Initialize(Transform hero);

  }
}