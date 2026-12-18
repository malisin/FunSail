using System.Collections.Generic;

namespace FunSail.Client.Shared.Services
{
    public interface ILocalStorageService
    {
        string? GetString(string key);
        void SetString(string key, string value);
        void Remove(string key);
    }

    public class InMemoryLocalStorageService : ILocalStorageService
    {
        private readonly Dictionary<string, string> _store = new();

        public string? GetString(string key) => _store.TryGetValue(key, out var val) ? val : null;

        public void SetString(string key, string value) => _store[key] = value;

        public void Remove(string key) => _store.Remove(key);
    }
}
