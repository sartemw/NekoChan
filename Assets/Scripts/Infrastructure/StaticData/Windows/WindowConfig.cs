using System;
using Infrastructure.UI.Services.Windows;
using Infrastructure.UI.Windows;

namespace Infrastructure.StaticData.Windows
{
  [Serializable]
  public class WindowConfig
  {
    public WindowId WindowId;
    public WindowBase Template;
  }
}