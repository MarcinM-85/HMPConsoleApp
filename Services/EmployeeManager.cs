using BeginnerChallengeConsoleApp.Interfaces;
using BeginnerChallengeConsoleApp.Models;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BeginnerChallengeConsoleApp.Services
{
    public class EmployeeManager
    {
        private readonly List<IEmployee> employees = new List<IEmployee>();
        //private readonly JsonStorageSync<IEmployee> jsonStorage = new JsonStorageSync<IEmployee>("Employees");
        private readonly JsonStorageAsync<IEmployee> jsonStorage = new JsonStorageAsync<IEmployee>("Employees");
        public int EmployeeCount
        {
            get { return this.employees.Count; }
        }
        public async Task<bool> EmployeeAdd()
        {
            Console.Write("Employee ID: ");
            int employeeId = this.ParseEmployeeId(Console.ReadLine()?.Trim());

            if (this.EmployeeExists(employeeId))
            {
                throw new InvalidOperationException($"Employee ID ({employeeId}) already exists.");
            }

            Console.Write("First Name: ");
            string? firstName = (Console.ReadLine()?.Trim());
            if (String.IsNullOrEmpty(firstName))
                throw new ArgumentException("Argument cannot be null or empty", "FirstName");

            Console.Write("Last Name: ");
            string? lastName = (Console.ReadLine()?.Trim());
            if (String.IsNullOrEmpty(lastName))
                throw new ArgumentException("Argument cannot be null or empty", "LastName");

            string[] workerTypes = Enum.GetNames(typeof(WorkerType));
            Console.Write($"Job Title ({string.Join(", ", workerTypes)}): ");
            string? input = Console.ReadLine()?.Trim().ToLower();
            if (!Enum.TryParse<WorkerType>(input, true, out var workerType))
            {
                throw new ArgumentException($"Invalid job title ({input}).", "WorkerType");
            }

            switch (workerType)
            {
                case WorkerType.Doctor:
                    await this.EmployeeAddDoctor(employeeId, firstName, lastName, workerType);
                    break;
                case WorkerType.Nurse:
                    await this.EmployeeAddNurse(employeeId, firstName, lastName, workerType);
                    break;
                case WorkerType.Custodian:
                    await this.EmployeeAddCustodian(employeeId, firstName, lastName, workerType);
                    break;
            }
            return true;
        }
        private async Task EmployeeAddDoctor(int employeeId, string firstName, string lastName, WorkerType workerType)
        {
            Console.Write("Speciality: ");
            string? specialization = (Console.ReadLine()?.Trim());
            if (String.IsNullOrEmpty(specialization))
                throw new ArgumentException("Argument cannot be null or empty", "Specialization");

            IEmployee newDoctor = new Doctor(employeeId, firstName, lastName, workerType, specialization);
            //this.jsonStorage.Store(newDoctor);
            await this.jsonStorage.StoreAsync(newDoctor);
            this.employees.Add(newDoctor);
        }
        private async Task EmployeeAddNurse(int employeeId, string firstName, string lastName, WorkerType workerType)
        {
            Console.Write("Level: ");

            string? level = (Console.ReadLine()?.Trim());
            if (String.IsNullOrEmpty(level))
                throw new ArgumentException("Argument cannot be null or empty", "Level");

            IEmployee newNurse = new Nurse(employeeId, firstName, lastName, workerType, level);
            //this.jsonStorage.Store(newNurse);
            await this.jsonStorage.StoreAsync(newNurse);
            this.employees.Add(newNurse);
        }
        private async Task EmployeeAddCustodian(int employeeId, string firstName, string lastName, WorkerType workerType)
        {
            IEmployee newCustodian = new Custodian(employeeId, firstName, lastName, workerType);
            //this.jsonStorage.Store(newCustodian);
            await this.jsonStorage.StoreAsync(newCustodian);
            this.employees.Add(newCustodian);
        }
        public bool EmployeeRemove()
        {
            Console.Write("Employee ID: ");
            int employeeId = this.ParseEmployeeId(Console.ReadLine()?.Trim());

            if (!this.EmployeeExists(employeeId))
            {
                throw new KeyNotFoundException($"Employee with ID ({employeeId}) doesn't exist.");
            }

            IEmployee? employee = this.employees.Find(e => e.EmployeeId == employeeId);
            if(employee != null)
            {
                this.employees.Remove(employee);
            }

            try
            {
                string storageFilePath = Path.Combine(this.jsonStorage.rootPath, Employee.MakeStorageFileName(employeeId));
                File.Delete(storageFilePath);
            }
            catch (Exception e)
            {
                throw new IOException($"Error while deleting employee file for ID ({employeeId}). Please contact your system administrator.", e);
            }

            return true;
        }
        public async Task EmployeeLoadAllAsync()
        {
            IEnumerable<IEmployee> loadedEmployees = await this.jsonStorage.LoadAllAsync<IEmployee>(this.DeserializeEmployeeAsync);
            this.employees.Clear();
            this.employees.AddRange(loadedEmployees);
        }
        public bool EmployeeExists(int employeeId)
        {
            string fileName = Employee.MakeStorageFileName(employeeId);
            return this.jsonStorage.Exists(fileName);
        }
        public bool EmployeeValidId(int employeeId)
        {
            string fileName = Employee.MakeStorageFileName(employeeId);
            return this.jsonStorage.Exists(fileName);
        }
        public IEmployee? EmployeeView()
        {
            if( this.EmployeeCount==0)
            {
                return null;
            }

            Console.WriteLine();
            Console.Write("Employee ID: ");
            int employeeId = this.ParseEmployeeId(Console.ReadLine()?.Trim());

            if (!this.EmployeeExists(employeeId))
            {
                throw new KeyNotFoundException($"Employee with ID ({employeeId}) doesn't exist.");
            }

            IEmployee? employee = this.employees.Find(e => e.EmployeeId == employeeId);
            if(employee==null)
                throw new KeyNotFoundException($"Employee with ID ({employeeId}) wasn't loaded.");

            return employee;
        }
        public IEnumerable<IPageable>? EmployeePage()
        {
            if (this.EmployeeCount == 0)
            {
                return null;
            }

            List<IPageable> employees = new List<IPageable>();
            foreach (IEmployee employee in this.employees)
            {
                if (employee is IPageable) {
                    employees.Add( (IPageable) employee);
                }
            }
            return employees;

        }
        private int ParseEmployeeId(string? rawId)
        {
            if (!int.TryParse(rawId, out int id))
                throw new ArgumentException("Invalid Employee ID – integer expected.", nameof(rawId));

            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(rawId), "Employee ID must be a valid integer greater than zero.");

            return id;
        }
        //Asynchronous
        private async Task<IEmployee?> DeserializeEmployeeAsync(Stream stream, JsonSerializerOptions options)
        {
            using var document = await JsonDocument.ParseAsync(stream);
            JsonElement root = document.RootElement;

            if (!root.TryGetProperty("WorkerType", out var workerTypeProp))
                throw new JsonException("Field 'WorkerType' not found in JSON.");

            // Pobieramy liczbę i rzutujemy na enum
            int typeInt = workerTypeProp.GetInt32();
            if (!Enum.IsDefined(typeof(WorkerType), typeInt))
                throw new JsonException($"Unknown 'WorkerType': {typeInt}");

            stream.Seek(0, SeekOrigin.Begin);

            WorkerType workerType = (WorkerType)typeInt;
            // Switch po enum
            return workerType switch
            {
                WorkerType.Doctor => await JsonSerializer.DeserializeAsync<Doctor>(stream, options),
                WorkerType.Nurse => await JsonSerializer.DeserializeAsync<Nurse>(stream, options),
                WorkerType.Custodian => await JsonSerializer.DeserializeAsync<Custodian>(stream, options),
                _ => throw new JsonException($"Unknown 'WorkerType': {workerType}")
            };
        }
        //Synchronous
        //public void EmployeeLoadAll()
        //{
        //    IEnumerable<IEmployee> loadedEmployees = this.jsonStorage.LoadAll<IEmployee>(this.DeserializeEmployee);
        //    this.employees.Clear();
        //    this.employees.AddRange(loadedEmployees);
        //}
        //private IEmployee? DeserializeEmployee(string json, JsonSerializerOptions options)
        //{
        //    JsonNode? node = JsonNode.Parse(json);

        //    if (node?["WorkerType"] == null)
        //        throw new JsonException("Field 'WorkerType' not found in JSON.");

        //    // Pobieramy liczbę i rzutujemy na enum
        //    int typeInt = node["WorkerType"]!.GetValue<int>();
        //    if (!Enum.IsDefined(typeof(WorkerType), typeInt))
        //        throw new JsonException($"Unknown 'WorkerType': {typeInt}");

        //    WorkerType workerType = (WorkerType)typeInt;

        //    // Switch po enum
        //    return workerType switch
        //    {
        //        WorkerType.Doctor => JsonSerializer.Deserialize<Doctor>(json, options),
        //        WorkerType.Nurse => JsonSerializer.Deserialize<Nurse>(json, options),
        //        WorkerType.Custodian => JsonSerializer.Deserialize<Custodian>(json, options),
        //        _ => throw new JsonException($"Unknown 'WorkerType': {workerType}")
        //    };
        //}
    }
}
