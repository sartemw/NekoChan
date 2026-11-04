namespace _1_Scripts.Infrastructure.Services.PersistentConfig
{
    public interface ISavedConfig : ISavedConfigReader
    {
        void UpdateConfig(ConfigData config);
    }
}