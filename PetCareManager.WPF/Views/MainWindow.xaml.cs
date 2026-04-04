using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PetCareManager.Core.ViewModels;
using PetCareManager.Data;

namespace PetCareManager.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //DataContext = new MainViewModel();

            DatabaseProvider provider = DatabaseProvider.SQLite; // here we change the provider under discussion

            var factory = new RepositoryFactory(provider);

            var vm = new MainViewModel(
                factory.CreateOwnerRepository(), 
                factory.CreatePetRepository(), 
                factory.CreateAppointmentRepository()
                );

            vm.CurrentDatabase = provider.ToString();

            DataContext = vm;

        }
    }
}