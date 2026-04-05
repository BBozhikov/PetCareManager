using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using PetCareManager.Avalonia.Views;
using PetCareManager.Core.ViewModels;
using PetCareManager.Data;
using System.Linq;

namespace PetCareManager.Avalonia
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                DisableAvaloniaDataAnnotationValidation();

                DatabaseProvider provider = DatabaseProvider.SqlServer; // here we change the provider under discussion

                var factory = new RepositoryFactory(provider);

                var vm = new MainViewModel(
                    factory.CreateOwnerRepository(),
                    factory.CreatePetRepository(),
                    factory.CreateAppointmentRepository()
                    );

                vm.CurrentDatabase = provider.ToString();

                desktop.MainWindow = new MainWindow
                {
                    DataContext = vm
                };
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void DisableAvaloniaDataAnnotationValidation()
        {
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }
    }
}