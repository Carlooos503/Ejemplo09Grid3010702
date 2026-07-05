using Microsoft.Extensions.DependencyInjection;

namespace Ejemplo09Grid3010702
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploGrid();
        }
    }
}