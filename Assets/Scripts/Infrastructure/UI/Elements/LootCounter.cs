using System.Net.Mime;
using Infrastructure.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Infrastructure.UI.Elements
{
  public class LootCounter : MonoBehaviour
  {
    public Text Counter;
    private WorldData _worldData;

    public void Construct(WorldData worldData)
    {
      _worldData = worldData;
      _worldData.LootData.Changed += UpdateCounter;

      UpdateCounter();
    }

    private void UpdateCounter()
    {
      Counter.text = $"{_worldData.LootData.Collected}";
    }
  }
}