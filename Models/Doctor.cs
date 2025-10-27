using BeginnerChallengeConsoleApp.Interfaces;
using System.Text.Json.Serialization;

namespace BeginnerChallengeConsoleApp.Models
{
    internal class Doctor : Employee, IPageable
    {
        public string Specialization { get; protected set; } = "";
        public Doctor(int EmployeeId, string FirstName, string LastName, WorkerType? WorkerType, string Specialization)
            :base(EmployeeId, FirstName, LastName, WorkerType)
        {
            this.Specialization = Specialization;
        }
        public override string ToString()
        {
            return  base.ToString() + 
                    $"Doctor ({this.Specialization})";
        }
        public string Page()
        {
            return $"Paging Doctor: {this.LastName}!";
        }
    }
}
