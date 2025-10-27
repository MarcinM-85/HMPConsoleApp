namespace BeginnerChallengeConsoleApp.Interfaces
{
    public interface IEmployee : IStorable
    {
        public int EmployeeId { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public WorkerType? WorkerType { get;}
    }
    public enum WorkerType
    {
        Doctor,
        Nurse,
        Custodian
    }
}
