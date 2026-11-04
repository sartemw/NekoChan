using System.Collections.Generic;

namespace _1_Scripts.Infrastructure.Services.PersistentConfig
{
    public interface IPersistentConfigService : IService
    {
        public List<ISavedConfigReader> ConfigReaders { get; set;}
        public ConfigData ConfigData{ get; set; }
    }
}