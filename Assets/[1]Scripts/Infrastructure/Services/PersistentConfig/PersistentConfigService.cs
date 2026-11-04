using System.Collections.Generic;

namespace _1_Scripts.Infrastructure.Services.PersistentConfig
{
    public class PersistentConfigService : IPersistentConfigService
    {
        public List<ISavedConfigReader> ConfigReaders { get; set;} = new List<ISavedConfigReader>();
        public ConfigData ConfigData{ get; set; }
    }
}