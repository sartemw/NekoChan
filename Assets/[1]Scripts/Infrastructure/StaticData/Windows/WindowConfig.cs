using System;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using _1_Scripts.Infrastructure.UI.Windows;

namespace _1_Scripts.Infrastructure.StaticData.Windows
{
  [Serializable]
  public class WindowConfig
  {
    public WindowId WindowId;
    public WindowBase Template;
  }
}