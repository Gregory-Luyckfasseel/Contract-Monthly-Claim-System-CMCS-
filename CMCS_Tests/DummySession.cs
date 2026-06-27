using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMCS.Tests
{
    public class DummySession : ISession
    {
        private readonly Dictionary<string, byte[]> _storage = new();

        public string Id => Guid.NewGuid().ToString();
        public bool IsAvailable => true;
        public IEnumerable<string> Keys => _storage.Keys;

        public void Clear() => _storage.Clear();
        public void Remove(string key) => _storage.Remove(key);
        public void Set(string key, byte[] value) => _storage[key] = value;
        public bool TryGetValue(string key, out byte[] value) => _storage.TryGetValue(key, out value);

        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void SetInt32(string key, int value) => Set(key, BitConverter.GetBytes(value));
        public int? GetInt32(string key)
        {
            if (TryGetValue(key, out var bytes) && bytes.Length == 4)
                return BitConverter.ToInt32(bytes, 0);
            return null;
        }

        public void SetString(string key, string value) => Set(key, Encoding.UTF8.GetBytes(value));
        public string GetString(string key)
        {
            if (TryGetValue(key, out var bytes))
                return Encoding.UTF8.GetString(bytes);
            return null;
        }
    }
}
