using Microsoft.Maui.Controls;
using NavegarEntreTelas.Views;

namespace NavegarEntreTelas
{
    public partial class AppShell : Shell
    {

        private static bool _routesRegistered;
        public AppShell()
        {
            InitializeComponent();

            if (!_routesRegistered)
            {
                Routing.RegisterRoute(nameof(Detalhes), typeof(Detalhes));
                _routesRegistered = true;
            }
        }

       
    }
}
