using BeginnerChallengeConsoleApp.Interfaces;
using BeginnerChallengeConsoleApp.Models;
using BeginnerChallengeConsoleApp.Services;
using System.Globalization;

internal class Program
{
    public static readonly string employeesFilesPath = @"C:\__employeeFiles";
    private static readonly EmployeeManager employeeManager = new EmployeeManager();
    private static bool running = true;
    static async Task Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");

        Initialize();
        while (running)
        {
            Console.Write(">");
            string? input = Console.ReadLine()?.Trim();
            if (!String.IsNullOrEmpty(input))
            {
                try
                {
                    await ProcessInput(input.ToLower());
                }
                catch (Exception e)
                {
                    if (e is IOException)
                        await ProcessInput("exit");
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }

    static void Initialize()
    {
        PrintHeader();
        PrintLoadedEmployees();
    }
    static void PrintHeader()
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Welcome to the Hospital Managment Portal");
        Console.WriteLine("Type \"help\" for available commands.");
        Console.WriteLine("----------------------------------------");
    }
    static void PrintLoadedEmployees()
    {
        Console.WriteLine($"Loaded {employeeManager.EmployeeCount} employees.");
        Console.WriteLine();
    }
    static void PrintHelp()
    {
        Console.WriteLine("\tAvailable Commands: ");

        List<string> messages = [
            "\tadd - Add a new employee to the portal.",
            "\tremove - Remove an employee from the portal.",
            "\tload - Load existing employees from file.",
            "\tview - View an employee.",
            "\tpage - Page all medical employees."
        ];
        PrintMessage(messages, ConsoleColor.Cyan);
    }
    static void PrintUnknownCommand()
    {
        List<string> messages = [
            "Command not recognized, please try again.",
            "Type \"help\" for available commands."
        ];
        PrintMessage(messages, ConsoleColor.DarkYellow);
    }
    static void PrintEmployee(IEmployee? employee)
    {
        if (employee == null)
            Console.WriteLine("No employees loaded.");
        else
        {
            Console.WriteLine();
            Console.WriteLine($"{employee.ToString()}");
        }
        Console.WriteLine();
    }
    static void PrintPageableEmployee(IEnumerable<IPageable>? list)
    {
        if (list == null)
            Console.WriteLine("No employees found to paging.");
        else
        {
            Console.WriteLine();
            foreach(IPageable pageable in list)
                Console.WriteLine( pageable.Page() );
        }
        Console.WriteLine();
    }
    static void PrintException(string message, Exception e)
    {
        List<string> messages = [
            $"{message}",
            $"{e.GetType()}: {e.Message}"
        ];
        PrintMessage(messages, ConsoleColor.Red);
    }
    public static void PrintMessage(List<string> messages, ConsoleColor? color = null)
    {
        Console.WriteLine();

        if (color != null)
            Console.ForegroundColor = (ConsoleColor)color;

        foreach (string message in messages)
            Console.WriteLine(message);

        Console.ResetColor();
        Console.WriteLine();
    }

    static async Task ProcessInput(string inputLine)
    {
        switch (inputLine)
        {
            case "help":
                PrintHelp();
                break;
            case "add":
                try
                {
                    if (await employeeManager.EmployeeAdd())
                    {
                        List<string> messages = [
                            "Employee added successfully."
                        ];
                        PrintMessage(messages, ConsoleColor.Green);
                        PrintLoadedEmployees();
                    }
                }
                catch (Exception e)
                {
                    PrintException("Employee not added", e);
                    throw;
                }
                break;
            case "remove":
                try
                {
                    if (employeeManager.EmployeeRemove())
                    {
                        List<string> messages = [
                            "Employee removed successfully."
                        ];
                        PrintMessage(messages, ConsoleColor.Green);
                        PrintLoadedEmployees();
                    }
                }
                catch (Exception e)
                {
                    PrintException("Employee cannot be removed", e);
                    throw;
                }
                break;
            case "load":
                try
                {
                    await employeeManager.EmployeeLoadAllAsync();
                    PrintLoadedEmployees();
                }
                catch (Exception e)
                {
                    PrintException("Loading Employee exception", e);
                    throw;
                }
                break;
            case "view":
                try
                {
                    IEmployee? employee = employeeManager.EmployeeView();
                    PrintEmployee(employee);
                }
                catch (Exception e)
                {
                    PrintException("View Employee exception", e);
                    throw;
                }
                break;
            case "page":
                try
                {
                    IEnumerable<IPageable>? employees = employeeManager.EmployeePage();
                    PrintPageableEmployee(employees);
                }
                catch (Exception e)
                {
                    PrintException("Page Employee exception", e);
                    throw;
                }
                break;
            case "exit":
                Program.running = false;
                break;
            default:
                PrintUnknownCommand();
                break;
        }
    }
}