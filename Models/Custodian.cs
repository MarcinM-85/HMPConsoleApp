using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json.Serialization;

namespace BeginnerChallengeConsoleApp.Models
{
    internal class Custodian : Employee
    {
        public Custodian(int EmployeeId, string FirstName, string LastName, WorkerType? WorkerType)
            : base(EmployeeId, FirstName, LastName, WorkerType)
        {
        }
    }
}
