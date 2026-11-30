using System.Collections.Generic;
using UnityEngine;

namespace Infrastructure.StaticData.Windows
{
  [CreateAssetMenu(menuName = "Static Data/Window static data", fileName = "WindowStaticData")]
  public class WindowStaticData : ScriptableObject
  {
    public List<WindowConfig> Configs;
  }
}