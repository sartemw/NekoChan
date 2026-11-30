namespace Infrastructure.Services.PersistentConfig
{
    public interface ISavedConfig : ISavedConfigReader
    {
        void UpdateConfig(ConfigData config);
    }
}