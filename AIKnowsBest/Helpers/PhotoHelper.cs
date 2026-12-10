using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace AIKnowsBest.Helpers;

public static class PhotoHelper
{
    public static async Task<string> CapturePhotoAsBase64Async()
    {
        var photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo == null)
            return string.Empty;

        return await ConvertToBase64Async(photo);
    }

    public static async Task<string> PickPhotoAsBase64Async()
    {
        var photo = await MediaPicker.Default.PickPhotoAsync();
        if (photo == null)
            return string.Empty;

        return await ConvertToBase64Async(photo);
    }

    public static async Task<bool> RequestPhotoPermissionsAsync()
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

    public static async Task<string> ShowPickerAndGetBase64Async(Page page)
    {
        string? action = await page.DisplayActionSheet(
            "Select Picture Source", "Cancel", null, "Camera", "Gallery");

        var hasPermission = await RequestPhotoPermissionsAsync();
        if (!hasPermission)
        {
            await Toast.Make("Camera permission is required.").Show();
            return string.Empty;
        }

        return action switch
        {
            "Camera" => await CapturePhotoAsBase64Async(),
            "Gallery" => await PickPhotoAsBase64Async(),
            _ => string.Empty
        };
    }

    private static readonly string AvatarPath =
        Path.Combine(FileSystem.AppDataDirectory, "avatar.txt");

    public static async Task SaveAvatarAsync(string base64)
    {
        await File.WriteAllTextAsync(AvatarPath, base64);
    }

    public static string LoadAvatar()
    {
        return File.Exists(AvatarPath) ? File.ReadAllText(AvatarPath) : string.Empty;
    }

    private static async Task<string> ConvertToBase64Async(FileResult photo)
    {
        using var stream = await photo.OpenReadAsync();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        return Convert.ToBase64String(memoryStream.ToArray());
    }
}
