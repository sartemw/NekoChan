using Infrastructure.Services.PersistentConfig;

namespace Infrastructure.Services.Localization
{
    public interface ILocalizationService : ISavedConfig
    {
        public void SetLanguage(string language);
    }
}