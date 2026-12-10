using System.Collections.Generic;
using GameElements;
using UnityEngine;

namespace Infrastructure.StaticData
{
  [CreateAssetMenu(fileName = "LevelData", menuName = "Static Data/Level")]
  public class LevelStaticData : ScriptableObject
  {
    public int NekoCounts;
    public int EnemyCounts;
    public string LevelKey;
    public List<EnemySpawnerStaticData> EnemySpawners;
    public Vector3 InitialHeroPosition;
    public LevelTransferStaticData LevelTransfer;
    public string Music;
    public bool Cutscene = false;
    public bool IsCompleted;
    public bool IsBossFight;
    
  }
}