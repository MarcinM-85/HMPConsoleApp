using System.Text.Json;

namespace BeginnerChallengeConsoleApp.Interfaces
{
    internal interface IStorageAsync<T> : IStorage<T>
    {
        Task StoreAsync(T item);
        Task<T?> LoadAsync<T>(string fileName, Func<Stream, JsonSerializerOptions, Task<T?>> deserializerAsync);
        Task<IEnumerable<T>> LoadAllAsync<T>(Func<Stream, JsonSerializerOptions, Task<T?>> deserializerAsync);
    }
}
