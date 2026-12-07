using System.Linq;
using GameElements;
using Infrastructure;
using Infrastructure.Events;
using Infrastructure.Logic;
using Infrastructure.Logic.EnemySpawners;
using Infrastructure.StaticData;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Editor
{
  [CustomEditor(typeof(LevelStaticData))]
  public class LevelStaticDataEditor : UnityEditor.Editor
  {
    private const string InitialPointTag = "PlayerInitialPoint";
    private const string LevelTransferInitialPointTag = "LevelTransferInitialPoint";
    
    public override void OnInspectorGUI()
    {
      base.OnInspectorGUI();

      
      LevelStaticData levelData = (LevelStaticData) target;

      if (GUILayout.Button("Collect"))
      {
        EventBus.Invoke(new ClickCollectStaticDataSignal());
        
        Collect(levelData, levelData.LevelTransfer.TransferTo);
      }
      
      EditorUtility.SetDirty(target);
    }

    public void Collect(LevelStaticData levelData, string transferTo)
    {
      levelData.EnemySpawners = FindObjectsByType<SpawnMarker>(FindObjectsSortMode.None)
        .Select(x => new EnemySpawnerStaticData(x.GetComponent<UniqueId>().Id, x.MonsterTypeId, x.transform.position))
        .ToList();

      levelData.LevelKey = SceneManager.GetActiveScene().name;
      
      if (GameObject.FindWithTag(InitialPointTag) != null)
        levelData.InitialHeroPosition = GameObject.FindWithTag(InitialPointTag).transform.position;
      else
        levelData.InitialHeroPosition = Vector3.zero;
      
      if (GameObject.FindWithTag(LevelTransferInitialPointTag) != null)
        levelData.LevelTransfer = new LevelTransferStaticData(transferTo, GameObject.FindWithTag(LevelTransferInitialPointTag).transform.position);
      else
        levelData.LevelTransfer.Position = Vector3.zero;
    }
  }
}