using PsychiApp.Views;

namespace PsychiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(StartCheckPage), typeof(StartCheckPage));
            Routing.RegisterRoute(nameof(HappinessCheckPage), typeof(HappinessCheckPage));
            Routing.RegisterRoute(nameof(ResilienceCheckPage), typeof(ResilienceCheckPage));
            Routing.RegisterRoute(nameof(BurnoutCheckPage), typeof(PsychiApp.Views.BurnoutCheckPage));
        }
    }
}
