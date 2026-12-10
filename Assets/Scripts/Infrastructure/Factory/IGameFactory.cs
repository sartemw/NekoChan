using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Base.example;
using Infrastructure.Logic.EnemySpawners;
using Infrastructure.Services;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.StaticData;
using UnityEngine;

namespace Infrastructure.Factory
{
  public interface IGameFactory : IService
  {
    List<ISavedProgressReader> ProgressReaders { get; }
    List<ISavedProgress> ProgressWriters { get; set; }
    List<Transform> NekoSpawnPoits { get; set; }
    List<Transform> EnemySpawnPoits { get; set; }
    GameObject HeroGameObject { get; set; }
    Task<GameObject> CreateHero(Vector3 at);
    Task<GameObject> CreateHud();
    Task<GameObject> CreateMonster(MonsterTypeId typeId, Transform parent);
    Task<LootPiece> CreateLoot();
    Task CreateEnemySpawner(string spawnerId, Vector3 at, MonsterTypeId monsterTypeId, bool isCutscene = false);
    void Cleanup();
    Task WarmUp();
    Task CreateLevelTransfer(Vector3 at);
    void SetupHero();
  }
}