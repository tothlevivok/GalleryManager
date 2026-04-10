using System.Configuration;
using System.Data;
using System.Windows;
using GalleryManager.Model;
using GalleryManager.ViewModel;

namespace GalleryManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private GalleryModel _model;
        private GalleryViewModel _viewModel;
        private MainWindow _window;

        public App() 
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model = new GalleryModel();
            _viewModel = new GalleryViewModel(_model);
            _window = new MainWindow();
            _window.DataContext = _viewModel;
            _window.Show();
        }
    }

}
