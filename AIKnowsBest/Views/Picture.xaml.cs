using System.Threading.Tasks;

namespace AIKnowsBest.Views;

public partial class Picture : ContentPage
{
	public Picture()
	{
		InitializeComponent();
	}

	private async void GetImage(object sender, EventArgs e)
	{
		string? action = await DisplayActionSheet("Select Picture Source", "Button", "Cancel", "Camera", "Gallery");



		/*var hasPermission = await Permissions.CheckStatusAsync<Permissions.Camera>();
		if (hasPermission != PermissionStatus.Granted)
		{
			await.Toast.Make("Camera permission is required to take a picture.").Show();
			return;
        }*/
		switch (action)
		{
			case "Camera":
				await DisplayAlert("Camera", "Camera selected", "OK");
    //            var photo = await MediaPicker.Default.CapturePhotoAsync();
				//if (photo != null)
				//{
					
				//}
				break;
			case "Gallery":
                await DisplayAlert("Gallery", "Gallery selected", "OK");
                /*var file = await MediaPicker.Default.PickPhotoAsync();
				if (file != null)
				{
					
				}*/
				break;
			default:
				break;
        }

    }
}