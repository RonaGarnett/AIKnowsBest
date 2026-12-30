using AIKnowsBest.Helpers;
using AIKnowsBest.Services;
using AIKnowsBest.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AIKnowsBest.ViewModels
{
    public class SignInViewModel : ViewModelBase
    {
        private string _userName;
        private string _password;
        private string _loginMessage;
        private bool _signInMessageVisible;
        private Color _signInMessageColor;
        private bool _entryAsPassword;
        private string _passwordIconCode;
        private string? _userImageBase64;
        private DBMokup _db;

        private readonly INavigation _navigation;
        public ICommand GoToSignUpCommand { get; }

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

        public string? UserImageBase64
        {
            get => _userImageBase64;
            set
            {
                if (_userImageBase64 != value)
                {
                    _userImageBase64 = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(UserImageSource));
                }
            }
        }

        public ImageSource? UserImageSource =>
            string.IsNullOrEmpty(_userImageBase64) ? null :
            ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(_userImageBase64)));

        public ICommand ShowPasswordCommand { get; set; }

        public ICommand SignInCommand { get; set; }

        private void OnSignInButtonClick()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword))
            {
                LoginMessage = AppMessages.EmptyFields;
                SignInMessageColor = Colors.Red;
            }
            else if ((_db.IsExist(UserName, UserPassword)))
            {
                //Update CurrentUser
                (App.Current as App)!.CurrentUser = _db.GetUser(UserName);
                //Move to MainPage
                Application.Current.Windows[0].Page = new AppShell();
            }
            else
            {
                LoginMessage = AppMessages.SignInMessageFail;
                SignInMessageColor = Colors.Red;
            }

            SignInMessageVisible = true;
        }

        private void TogglePasswordButtonClicked()
        {
            //var btn = sender as Button;
            //var btn = (Button)sender;
            //btn.Text = "new text";

            if (EntryAsPassword)
                PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            else
                PasswordIconCode = FontHelper.OPEN_EYE_ICON;
            EntryAsPassword = !EntryAsPassword;
        }

        private async void NavigateToSignUp()
        {
            if (_navigation != null)
            {
                await _navigation.PushAsync(new SignUp());
            }
        }

        public SignInViewModel(INavigation navigation)
        {
            _navigation = navigation;
            _entryAsPassword = true;
            _passwordIconCode = FontHelper.OPEN_EYE_ICON;
            _db = new DBMokup();

            ShowPasswordCommand = new Command(TogglePasswordButtonClicked);
            SignInCommand = new Command(OnSignInButtonClick);

            var saved = PhotoHelper.LoadAvatar();
            if (!string.IsNullOrEmpty(saved))
                UserImageBase64 = saved;

            GoToSignUpCommand = new Command(NavigateToSignUp);

            //if ((App.Current as App)?.IsDebugMode == true)
            //{
            //    UserName = "admin@mail.com";
            //    UserPassword = " 123456";
            //}
        }
    }
}
