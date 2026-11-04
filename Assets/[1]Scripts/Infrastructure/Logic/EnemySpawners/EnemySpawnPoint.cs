using System.Collections.Generic;
using _1_Scripts.Infrastructure.Data;
using _1_Scripts.Infrastructure.Factory;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.StaticData;
using _Project.CodeBase.Enemy.Base;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Logic.EnemySpawners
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
      else 
          Spawn();
    }

    public void UpdateProgress(PlayerProgress progress)
    {
      List<string> slainSpawnersList = progress.KillData.ClearedSpawners;
      
      if(_slain && !slainSpawnersList.Contains(Id))
        slainSpawnersList.Add(Id);
    }

    private async void Spawn()
    {
      GameObject monster = await _factory.CreateMonster(MonsterTypeId, transform);
      _enemyDeath = monster.GetComponent<EnemyDeath>();
      //_enemyDeath.Happened += Slay;
    }

    private void Slay()
    {
      //if (_enemyDeath != null)
       // _enemyDeath.Happened -= Slay;
      
      _slain = true;
    }
  }
}