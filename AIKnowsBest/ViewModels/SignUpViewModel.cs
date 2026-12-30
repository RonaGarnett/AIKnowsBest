using AIKnowsBest.Helpers;
using AIKnowsBest.Models;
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
    public class SignUpViewModel : ViewModelBase
    {
        private string _userName;
        private string _email;
        private string _password;
        private string _mobile;
        private bool _entryAsPassword;
        private string _passwordIconCode;
        private DBMokup _db;
        private string _message;
        private bool _messageVisibility;
        private string? _userImageBase64;
        private AppUser _user;
        private readonly INavigation _navigation;
        public ICommand GoToSignInCommand { get; }

        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                }
            }
        }
        public string UserEmail
        {

            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                }
            }
        }
        public string UserPassword
        {

            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Mobile
        {

            get => _mobile;
            set
            {
                if (_mobile != value)
                {
                    _mobile = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }
        public string PasswordIconCode
        {

            get => _passwordIconCode;
            set
            {
                if (_passwordIconCode != value)
                {
                    _passwordIconCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Message
        {
                get => _message;
                set
                {
                    if (_message != value)
                    {
                        _message = value;
                        OnPropertyChanged();
                    }
            }
        }

        public bool MessageVisible
        {
            get => _messageVisibility;
            set
            {
                if (_messageVisibility != value)
                {
                    _messageVisibility = value;
                    OnPropertyChanged();
                }
            }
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

        public ICommand? ShowPasswordCommand { get; }
        public ICommand? SignUpCommand { get; }

        private void TogglePasswordButton()
        {
            if (EntryAsPassword)
                PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            else
                PasswordIconCode = FontHelper.OPEN_EYE_ICON;
            EntryAsPassword = !EntryAsPassword;

        }

        private void OnSignUpButtonClick()
        {
            if (_db.IsExist(UserEmail, UserPassword))
            {
                Message = "Already taken";
            }
            else
            {
                _user = new AppUser
                {
                    UserName = this.UserName,
                    UserEmail = this.UserEmail,
                    UserPassword = this.UserPassword,
                    UserMobile = this.Mobile
                };

                //Insert the new user into the database
                _db!.Insert(_user);
                //Update the CurrentUser in the App class with the newly created user
                (App.Current as App)!.CurrentUser = _user;
                //Go to main page after successful registration
                Application.Current.Windows[0].Page = new AppShell();
            }

            MessageVisible = true;
        }

        private async void NavigateToSignIn()
        {
            if (_navigation != null)
            {
                await _navigation.PopAsync();
            }
        }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            _entryAsPassword = true;
            _passwordIconCode = FontHelper.OPEN_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton);
            SignUpCommand = new Command(OnSignUpButtonClick);
            _db = new DBMokup();

            var saved = PhotoHelper.LoadAvatar();
            if (!string.IsNullOrEmpty(saved))
                UserImageBase64 = saved;

            GoToSignInCommand = new Command(NavigateToSignIn);

            /*if ((App.Current as App)!.IsDebugMode == true)
            {
                FirstName = "Amigo";
                LastName = "Cartel";
                UserEmail = "amigo.cartel@example.com";
                UserPassword = " 123456 ";
                UserMobile = " 0527766545 ";
            }*/
        }

    }
}
