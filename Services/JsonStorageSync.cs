using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json;
using System.IO;

namespace BeginnerChallengeConsoleApp.Services
{
    internal class JsonStorageSync<T> : IStorageSync<T> where T : IStorable
    {
        public static readonly JsonSerializerOptions defaultSerializeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
        };
        public string rootPath { get; private set; } = @"C:/_AppStorageData";
        public JsonStorageSync(string path)
        {
            this.rootPath = Path.Combine(rootPath, path);
        }
        public bool Exists(string fileName)
        {
            string storageFilePath = Path.Combine(rootPath, fileName);
            return File.Exists(storageFilePath);
        }
        public void Store(T item)
        {
            string storageFilePath = Path.Combine(rootPath, item.StorageFileName);

            var storageDirectoryPath = Path.GetDirectoryName(storageFilePath);

            try
            {
                if (storageDirectoryPath != null && !Directory.Exists(storageDirectoryPath))
                {
                    Directory.CreateDirectory(storageDirectoryPath);
                }

                string json = JsonSerializer.Serialize(item, item.GetType(), JsonStorageSync<T>.defaultSerializeOptions);
                File.WriteAllText(storageFilePath, json);
            }
            catch (Exception e)
            {
                throw new IOException($"Error while create employee file. Please contact your system administrator.", e);
            }
        }
        public T? Load<T>(string fileName, Func<string, JsonSerializerOptions, T?> deserializer)
        {
            string storageFilePath = Path.Combine(rootPath, fileName);
            
            string json = File.ReadAllText(storageFilePath);

            if (string.IsNullOrEmpty(json))
            {
                throw new FileNotFoundException("Employee file doesn't exist", fileName);
            }
            else
            {
                T? item = deserializer(json, defaultSerializeOptions);
                if (item == null)
                {
                    throw new JsonException($"Cannot deserialize file {storageFilePath}. Null returned.");
                }

                return item;
            }
        }

        public IEnumerable<T> LoadAll<T>(Func<string, JsonSerializerOptions, T?> deserializer)
        {
            if (!Directory.Exists(this.rootPath))
                throw new DirectoryNotFoundException($"Directory '{this.rootPath}' doesn't exist.");

            List<T> items = new List<T>();
            foreach (var filePath in Directory.GetFiles(this.rootPath, "*.json"))
            {
                try
                {
                    T? item = this.Load<T>( Path.GetFileName(filePath), deserializer );
                    if (item != null)
                        items.Add( item );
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
