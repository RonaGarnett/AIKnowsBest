using AIKnowsBest.Models;
using AIKnowsBest.Views;

namespace AIKnowsBest
{
    public partial class App : Application
    {
        public AppUser? CurrentUser { get; set; }
        public bool IsDebugMode { get; set; } = false;

        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    //var navPage = new NavigationPage(new SignIn());
        //    return new Window(new AppShell());
        //}
    }
}