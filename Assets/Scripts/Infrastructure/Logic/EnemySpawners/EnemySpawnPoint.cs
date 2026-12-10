using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Base.example;
using Infrastructure.Data;
using Infrastructure.Factory;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.StaticData;
using UnityEngine;

namespace Infrastructure.Logic.EnemySpawners
{
  public class EnemySpawnPoint : MonoBehaviour, ISavedProgress
  {
    public MonsterTypeId MonsterTypeId;
    
    public string Id { get; set; }

    private IGameFactory _factory;
    
    private EnemyDeath _enemyDeath;

    private bool _slain;
    private bool _isCutscene;

    public void Construct(IGameFactory gameFactory, bool isCutscene = false)
    {
      _factory = gameFactory;
      _isCutscene = isCutscene;
    }

    private void OnDestroy()
    {
      if (_enemyDeath != null)
        _enemyDeath.Happened -= Slay;
    }

    public void LoadProgress(PlayerProgress progress)
    {
      if (progress.KillData.ClearedSpawners.Contains(Id))
        _slain = true;
      
      //убрать, чтобы спаунился сразу
      //else 
      //    Spawn();
    }

    public void UpdateProgress(PlayerProgress progress)
    {
      List<string> slainSpawnersList = progress.KillData.ClearedSpawners;
      
      if(_slain && !slainSpawnersList.Contains(Id))
        slainSpawnersList.Add(Id);
    }

    public async Task<GameObject> Spawn()
    {
      GameObject monster = await _factory.CreateMonster(MonsterTypeId, transform);
      
      _enemyDeath = monster.GetComponent<EnemyDeath>();
      //_enemyDeath.Happened += Slay;

      return monster;
    }

    private void Slay()
    {
      if (_enemyDeath != null)
        _enemyDeath.Happened -= Slay;
      
      _slain = true;
    }
  }
}