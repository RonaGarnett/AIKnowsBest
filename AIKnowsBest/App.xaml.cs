using AIKnowsBest.Views;

namespace AIKnowsBest
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignIn());
            return new Window(navPage);
        }
    }
}