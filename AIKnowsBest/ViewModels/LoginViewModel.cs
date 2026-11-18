using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AIKnowsBest.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private string _userName;
    private string _password;

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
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

    public string Password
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

    public bool IsSignInButtonEnabled
    {
        get
        {
            return !string.IsNullOrWhiteSpace(UserName)
                && !string.IsNullOrWhiteSpace(Password);
        }
    }
}