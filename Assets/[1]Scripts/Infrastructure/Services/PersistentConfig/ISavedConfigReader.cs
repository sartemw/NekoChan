namespace _1_Scripts.Infrastructure.Services.PersistentConfig
{
    public interface ISavedConfigReader
    {
        void LoadConfig(ConfigData config);
    }
}