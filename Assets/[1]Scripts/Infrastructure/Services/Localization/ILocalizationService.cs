using _1_Scripts.Infrastructure.Services.PersistentConfig;

namespace _1_Scripts.Infrastructure.Services.Localization
{
    public interface ILocalizationService : ISavedConfig
    {
        public void SetLanguage(string language);
    }
}