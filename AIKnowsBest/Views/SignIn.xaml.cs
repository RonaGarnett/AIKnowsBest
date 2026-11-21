using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.ViewModels;
namespace AIKnowsBest.Views;

public partial class SignIn : ContentPage
{

    public SignIn()
    {
        InitializeComponent();
        BindingContext = new SignInViewModel();
    }

}