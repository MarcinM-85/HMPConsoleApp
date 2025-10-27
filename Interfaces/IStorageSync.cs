using System.Text.Json;

namespace BeginnerChallengeConsoleApp.Interfaces
{
    internal interface IStorageSync<T> : IStorage<T>
    {
        void Store(T item);
        void StoreList(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                Store(item);
            }
        }
        T? Load<T>(string fileName, Func<string, JsonSerializerOptions, T?> deserializer);
        IEnumerable<T> LoadAll<T>(Func<string, JsonSerializerOptions, T?> deserializer);
    }
}
