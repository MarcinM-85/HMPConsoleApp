using System.Text.Json;

namespace BeginnerChallengeConsoleApp.Interfaces
{
    internal interface IStorage<T>
    {
        public string rootPath { get; }
        bool Exists(string filename);
    }
}
