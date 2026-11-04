using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.Input
{
  public class MobileInputService : InputService
  {
    public override Vector2 Axis => SimpleInputAxis();
  }
}