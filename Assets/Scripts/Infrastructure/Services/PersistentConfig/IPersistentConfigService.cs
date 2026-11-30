using System.Collections.Generic;

namespace Infrastructure.Services.PersistentConfig
{
    public interface IPersistentConfigService : IService
    {
        public List<ISavedConfigReader> ConfigReaders { get; set;}
        public ConfigData ConfigData{ get; set; }
    }
}