using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json;
using System.IO;

namespace BeginnerChallengeConsoleApp.Services
{
    internal class JsonStorageAsync<T> : IStorageAsync<T> where T : IStorable
    {
        public static readonly JsonSerializerOptions defaultSerializeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
        };
        public string rootPath { get; private set; } = @"C:/_AppStorageData";
        public JsonStorageAsync(string path)
        {
            this.rootPath = Path.Combine(rootPath, path);
        }
        public bool Exists(string fileName)
        {
            string storageFilePath = Path.Combine(rootPath, fileName);
            return File.Exists(storageFilePath);
        }
        public async Task StoreAsync(T item)
        {
            string storageFilePath = Path.Combine(rootPath, item.StorageFileName);

            var storageDirectoryPath = Path.GetDirectoryName(storageFilePath);

            try
            {
                if (storageDirectoryPath != null && !Directory.Exists(storageDirectoryPath))
                {
                    Directory.CreateDirectory(storageDirectoryPath);
                }

                using var stream = File.Create(storageFilePath, 4096, FileOptions.Asynchronous);

                await JsonSerializer.SerializeAsync(stream, item, item.GetType(), JsonStorageAsync<T>.defaultSerializeOptions);

                await stream.DisposeAsync();
            }
            catch (Exception e)
            {
                throw new IOException($"Error while create employee file. Please contact your system administrator. {e.Message}", e);
            }
        }
        public async Task<T?> LoadAsync<T>(string fileName, Func<Stream, JsonSerializerOptions, Task<T?>> deserializerAsync)
        {
            string storageFilePath = Path.Combine(rootPath, fileName);

            using var stream = new FileStream(storageFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);

            T? item = await deserializerAsync(stream, defaultSerializeOptions);
            if (item == null)
            {
                throw new JsonException($"Cannot deserialize file {storageFilePath}. Null returned.");
            }

            return item;
        }

        public async Task<IEnumerable<T>> LoadAllAsync<T>(Func<Stream, JsonSerializerOptions, Task<T?>> deserializerAsync)
        {
            if (!Directory.Exists(this.rootPath))
                throw new DirectoryNotFoundException($"Directory '{this.rootPath}' doesn't exist.");

            List<T> items = new List<T>();
            foreach (var filePath in Directory.GetFiles(this.rootPath, "*.json"))
            {
                try
                {
                    T? item = await this.LoadAsync<T>(Path.GetFileName(filePath), deserializerAsync);
                    if (item != null)
                        items.Add(item);
                }
                catch (Exception e)
                {
                    throw new IOException($"Error while loading file ({filePath}). Please contact your system administrator.", e);
                }
            }
            return items;
        }
    }
}
