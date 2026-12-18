using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FunSail.Client.Shared.Services;
using Microsoft.Maui.Storage;

namespace FunSail.Client.Mobile.Services;

/// <summary>
/// Cross-platform persistent file-backed key/value storage for Android, iOS, macOS, and Windows (packaged and unpackaged).
/// </summary>
public class MauiPreferencesStorageService : ILocalStorageService
{
    private readonly string _storeFilePath;
    private readonly object _lock = new();
    private Dictionary<string, string> _cache = new();

    public MauiPreferencesStorageService()
    {
        string baseDir;
#if WINDOWS
        baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FunSail");
#else
        baseDir = FileSystem.AppDataDirectory;
#endif
        Directory.CreateDirectory(baseDir);
        _storeFilePath = Path.Combine(baseDir, "funsail_storage.json");
        LoadFromDisk();
    }

    public string? GetString(string key)
    {
        lock (_lock)
        {
            return _cache.TryGetValue(key, out var val) ? val : null;
        }
    }

    public void SetString(string key, string value)
    {
        lock (_lock)
        {
            _cache[key] = value;
            SaveToDisk();
        }
    }

    public void Remove(string key)
    {
        lock (_lock)
        {
            if (_cache.Remove(key))
            {
                SaveToDisk();
            }
        }
    }

    private void LoadFromDisk()
    {
        try
        {
            if (!File.Exists(_storeFilePath)) return;
            var json = File.ReadAllText(_storeFilePath);
            if (string.IsNullOrWhiteSpace(json)) return;
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (data != null) _cache = data;
        }
        catch
        {
            _cache = new();
        }
    }

    private void SaveToDisk()
    {
        try
        {
            var json = JsonSerializer.Serialize(_cache);
            File.WriteAllText(_storeFilePath, json);
        }
        catch
        {
            // Ignore transient IO failures
        }
    }
}
