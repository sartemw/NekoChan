using System.Collections.Generic;
using System.Threading.Tasks;
using _1_Scripts.Infrastructure.Services;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.StaticData;
using _Project.CodeBase.Enemy.Base;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Factory
{
  public interface IGameFactory : IService
  {
    List<ISavedProgressReader> ProgressReaders { get; }
    List<ISavedProgress> ProgressWriters { get; set; }
    GameObject HeroGameObject { get; set; }
    Task<GameObject> CreateHero(Vector3 at);
    Task<GameObject> CreateHud();
    Task<GameObject> CreateMonster(MonsterTypeId typeId, Transform parent);
    Task<LootPiece> CreateLoot();
    Task CreateEnemySpawner(string spawnerId, Vector3 at, MonsterTypeId monsterTypeId, bool isCutscene = false);
    void Cleanup();
    Task WarmUp();
    Task CreateLevelTransfer(Vector3 at);
  }
}