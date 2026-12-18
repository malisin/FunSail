using FunSail.Client.Shared.Services;
using Microsoft.Maui.Storage;

namespace FunSail.Client.Mobile.Services;

public class MauiPreferencesStorageService : ILocalStorageService
{
    public string? GetString(string key)
    {
        return Preferences.Default.ContainsKey(key)
            ? Preferences.Default.Get(key, string.Empty)
            : null;
    }

    public void SetString(string key, string value)
    {
        Preferences.Default.Set(key, value);
    }

    public void Remove(string key)
    {
        Preferences.Default.Remove(key);
    }
}
