using AstraCore.App.Services;
namespace AstraCore.App.ViewModel
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly ConfigurationService _configurationService;
        public MainWindowViewModel(ConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        public string ApplicationName => _configurationService.ApplicationName;
        public string ApplicationVersion => _configurationService.Version;
        public string Theme => _configurationService.Theme;
    }
}