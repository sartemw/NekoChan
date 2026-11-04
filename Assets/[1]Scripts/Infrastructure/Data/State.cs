using System;

namespace _1_Scripts.Infrastructure.Data
{
  [Serializable]
  public class State
  {
    public float CurrentHP;
    public float MaxHP;

    public void ResetHP()
    {
      CurrentHP = MaxHP;
    }
  }
}