using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.ViewModels;
namespace AIKnowsBest.Views;

public partial class SignIn : ContentPage
{
    public SignIn()
    {
        InitializeComponent();
        BindingContext = new SignInViewModel(this.Navigation);
    }

    private async void GetImage(object sender, EventArgs e)
    {
        string base64 = await PhotoHelper.ShowPickerAndGetBase64Async(this);
        if (!string.IsNullOrEmpty(base64) && BindingContext is SignInViewModel vm)
        {
            vm.UserImageBase64 = base64;
            await PhotoHelper.SaveAvatarAsync(base64);
        }
    }
}