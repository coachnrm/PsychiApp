
using PsychiApp.ViewModels;
using PsychiApp.Views;
using System.Collections.ObjectModel;

namespace PsychiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new HomeViewModel();
        }

        private async void StartCheck_Tapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(StartCheckPage));
        }
    }
}
