using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.ViewModels;
namespace AIKnowsBest.Views;

public partial class SignUp : ContentPage
{
    public SignUp()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(this.Navigation);
        //Register user into DB
        //Save User to Current User
        //Go to Main Page
    }

    private async void GetImage(object sender, EventArgs e)
    {
        string base64 = await PhotoHelper.ShowPickerAndGetBase64Async(this);
        if (!string.IsNullOrEmpty(base64) && BindingContext is SignUpViewModel vm)
        {
            vm.UserImageBase64 = base64;
            await PhotoHelper.SaveAvatarAsync(base64);
        }
    }
}