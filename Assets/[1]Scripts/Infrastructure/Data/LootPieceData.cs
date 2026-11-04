using System;

namespace _1_Scripts.Infrastructure.Data
{
  [Serializable]
  public class LootPieceData
  {
    public Vector3Data Position;
    public Loot Loot;

    public LootPieceData(Vector3Data position, Loot loot)
    {
      Position = position;
      Loot = loot;
    }
  }
}