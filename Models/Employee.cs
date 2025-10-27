using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json.Serialization;

namespace BeginnerChallengeConsoleApp.Models
{
    abstract class Employee : IEmployee
    {
        public int EmployeeId { get; protected set; }
        public string FirstName { get; protected set; } = "";
        public string LastName { get; protected set; } = "";
        public WorkerType? WorkerType { get; protected set; } = null;
        [JsonIgnore]
        public string StorageFileName { get; protected set; } = "";
        public Employee(int EmployeeId, string FirstName, string LastName, WorkerType? WorkerType)
        {
            this.EmployeeId = EmployeeId;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.WorkerType = WorkerType;
            this.StorageFileName = MakeStorageFileName(this.EmployeeId);
        }
        public static string MakeStorageFileName(int employeeId)
        {
            return $"{employeeId.ToString().PadLeft(12, '0')}.json";
        }
        public override string ToString()
        {
            return  $"Details for {this.EmployeeId}:\n" +
                    $"{this.FirstName}, {this.LastName}\n";
        }
    }
}
