namespace AIKnowsBest.Views;

public partial class SignIn : ContentPage
{
	public SignIn()
	{
		InitializeComponent();
	}

	private void TogglePasswordButton(object sender EventArgs e)
	{
		var visBtn = sender as Button;
		PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
	}
}