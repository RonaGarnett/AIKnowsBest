using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using System.Threading.Tasks;

namespace AIKnowsBest.Views;

public partial class Picture : ContentPage
{
    private string? _userImageBase64;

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

    public ImageSource? UserImageSource => ImageSource.FromStream(() =>
    {
        byte[] bytes = Convert.FromBase64String(UserImageBase64!);
        return new MemoryStream(bytes);
    });

    public Picture()
	{
		InitializeComponent();
        BindingContext = this;
    }

	private async void GetImage(object sender, EventArgs e)
	{
		// Launcher
		string? action = await DisplayActionSheet("Select Picture Source", "Button", "Cancel", "Camera", "Gallery");

        // Check for camera permission
        var hasPermission = await RequestCameraPermissionAsync();
        if (!hasPermission)
        {
            await Toast.Make("Camera permission is required to take a picture.").Show();
            return;
        }

        switch (action)
		{
			case "Camera":
				await TakePhotoAsync();
				break;
			case "Gallery":
                await SelectPhotoAsync();
				break;
			default:
				break;
        }
	}

    async Task<string> CaptureImageAsBase64Async()
    {
        if (MediaPicker.IsCaptureSupported)
        {
            var photo = await MediaPicker.CapturePhotoAsync();
            if (photo != null)
            {
                using var stream = await photo.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                return Convert.ToBase64String(imageBytes);
            }

            return null;
        }
        else
        {
            await Toast.Make("Camera is not supported on this device.", ToastDuration.Short, 14).Show();
            return null;
        }
    }

    private async Task TakePhotoAsync()
    {
        try
        {
            string base64 = await CaptureImageAsBase64Async();
            if (!string.IsNullOrEmpty(base64))
            {
                UserImageBase64 = base64;
                OnPropertyChanged(nameof(UserImageSource));
            }
        }
        catch (Exception ex)
        {
            await Toast.Make($"Error taking photo: {ex.Message}", ToastDuration.Short, 14).Show();
        }
    }


    private async Task SelectPhotoAsync()
    {
        try
        {
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Select a photo"
            });
            if (result != null)
            {
                using var stream = await result.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                UserImageBase64 = Convert.ToBase64String(imageBytes);
                OnPropertyChanged(nameof(UserImageSource));
            }

        }
        catch (Exception ex)
        {
            await Toast.Make($"Error selecting photo: {ex.Message}", ToastDuration.Short, 14).Show();
        }
    }

    public async Task<bool> RequestCameraPermissionAsync()
    {
        var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
        var storageReadStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
        var storageWriteStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

        if (cameraStatus != PermissionStatus.Granted)
            cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();

        if (storageReadStatus != PermissionStatus.Granted)
            storageReadStatus = await Permissions.RequestAsync<Permissions.StorageRead>();

        if (storageWriteStatus != PermissionStatus.Granted)
            storageWriteStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();

        return cameraStatus == PermissionStatus.Granted &&
                    storageReadStatus == PermissionStatus.Granted &&
                        storageWriteStatus == PermissionStatus.Granted;
    }
}