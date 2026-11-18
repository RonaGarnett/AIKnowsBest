using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.ViewModels;
namespace AIKnowsBest.Views;

public partial class SignIn : ContentPage
{
    private string _userName;
    private string _password;
    private string _loginMessage;
    private bool _signInMessageVisible;
    private Color _signInMessageColor;
    private bool _entryAsPassword;
    private string _passwordIconCode;
    private DBMokup _db;

    public bool EntryAsPassword
    {
        get { return _entryAsPassword; }
        set
        {
            _entryAsPassword = value;
            OnPropertyChanged();
        }
    }

    public string PasswordIconCode
    {
        get { return _passwordIconCode; }
        set
        {
            _passwordIconCode = value;
            OnPropertyChanged();
        }
    }

    public string UserName
    {
        get { return _userName; }
        set
        {
            if (value != _userName)
            {
                _userName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSignInButtonEnabled));
            }
        }
    }
    public string UserPassword
    {
        get { return _password; }
        set
        {
            if (value != _password)
            {
                _password = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSignInButtonEnabled));
            }
        }
    }

    public string LoginMessage
    {
        get => _loginMessage;
        set
        {
            if (_loginMessage != value)
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SignInMessageVisible
    {
        get => _signInMessageVisible;
        set
        {

            if (value != _signInMessageVisible)
            {
                _signInMessageVisible = value;
                OnPropertyChanged();
            }

        }
    }

    public Color SignInMessageColor
    {
        get => _signInMessageColor;
        set
        {

            if (value != _signInMessageColor)
            {
                _signInMessageColor = value;
                OnPropertyChanged();
            }

        }
    }

    public bool IsSignInButtonEnabled
    {
        get => !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));
    }

    public SignIn()
	{
		InitializeComponent();
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.OPEN_EYE_ICON;
        BindingContext = this;
        _db = new DBMokup();
    }

    private void TogglePasswordButton(object sender, EventArgs e)
    {
        var visBtn = sender as Button;
        if (EntryAsPassword)
            visBtn!.Text = FontHelper.CLOSED_EYE_ICON;
        else
            visBtn!.Text = FontHelper.OPEN_EYE_ICON;

        EntryAsPassword = !EntryAsPassword;
    }

    private void OnSignInButtonClick(object sender, EventArgs e)
    {
        if (_db.IsExist(UserName, UserPassword))
        {
            LoginMessage = AppMessages.SignInMessageSuccess;
            SignInMessageColor = Colors.Green;
            //Navigate to MainPage
        }
        else
        {
            LoginMessage = AppMessages.SignInMessageFail;
            SignInMessageColor = Colors.Red;
        }

        SignInMessageVisible = true;
    }

    private void TogglePassordButtonClicked(object sender, EventArgs e)
    {
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
        else
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
        EntryAsPassword = !EntryAsPassword;
    }

}