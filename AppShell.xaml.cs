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
            Routing.RegisterRoute(nameof(StressCheckPage), typeof(PsychiApp.Views.StressCheckPage));
            Routing.RegisterRoute(nameof(TwoQPlusPage), typeof(PsychiApp.Views.TwoQPlusPage));
            Routing.RegisterRoute(nameof(NineQPage), typeof(PsychiApp.Views.NineQPage));
            Routing.RegisterRoute(nameof(Suicide8QPage), typeof(PsychiApp.Views.Suicide8QPage));
            Routing.RegisterRoute(nameof(MentalHealthResultPage), typeof(MentalHealthResultPage));
        }
    }
}
