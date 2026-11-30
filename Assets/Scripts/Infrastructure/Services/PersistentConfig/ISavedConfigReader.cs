namespace Infrastructure.Services.PersistentConfig
{
    public interface ISavedConfigReader
    {
        void LoadConfig(ConfigData config);
    }
}