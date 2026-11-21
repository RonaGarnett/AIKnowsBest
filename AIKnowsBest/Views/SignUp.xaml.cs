using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.ViewModels;
namespace AIKnowsBest.Views;

public partial class SignUp : ContentPage
{
    public SignUp()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel();
        //Register user into DB
        //Save User to Current User
        //Go to Main Page
    }
}