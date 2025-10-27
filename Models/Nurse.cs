using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json.Serialization;

namespace BeginnerChallengeConsoleApp.Models
{
    internal class Nurse : Employee, IPageable
    {
        public string Level { get; protected set; } = "";
        public Nurse(int EmployeeId, string FirstName, string LastName, WorkerType? WorkerType, string Level)
            : base(EmployeeId, FirstName, LastName, WorkerType)
        {
            this.Level = Level;
        }
        public override string ToString()
        {
            return  base.ToString() +
                    $"Nurse ({this.Level})";
        }
        public string Page() 
        {
            return $"Paging Nurse: {this.LastName}!";
        }
    }
}
