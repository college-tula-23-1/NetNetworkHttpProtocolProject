using WebServerRestApiApp;
using System.Net.Http.Json;
using WebClientRestApiApp;

using HttpClient client = new();
string path = @"https://localhost:7163/api/data";

bool isQuit;
while(true)
{
    int menu = Menu();

    isQuit = false;

    switch(menu)
    {
        case 1: await GetAllAsync(); break;
        case 2: await GetEmployeeAsync(); break;
        case 3: await AddEmployeeAsync(); break;
        case 4: await EditEmployeeAsync(); break;
        case 5: await DeleteEmployeeAsync(); break;

        case 0: isQuit = true; break;
    }
    if (isQuit) break;

    Console.WriteLine("Press any key...");
    Console.ReadKey();
}

int Menu()
{
    Console.Clear();
    Console.WriteLine("User's menu:");
    Console.WriteLine(new string('-', 20));
    Console.WriteLine("1: All Employees");
    Console.WriteLine("2: Get Employee");
    Console.WriteLine("3: Add Employee");
    Console.WriteLine("4: Edit Employee");
    Console.WriteLine("5: Delete Employee");

    Console.WriteLine("0: Quit");
    Console.WriteLine(new string('-', 20));

    Console.Write("Input your choise: ");
    return Convert.ToInt32(Console.ReadLine());
}

async Task<List<Employee>?> GetAllAsync()
{
    List<Employee>? employees 
        = await client.GetFromJsonAsync<List<Employee>>(path);

    if (employees is null) return null;

    Console.WriteLine("\n\nEmployees List:");
    Console.WriteLine(new string('-', 20));
    foreach(var employee in employees)
        Console.WriteLine(employee);

    return employees;
}

async Task<Employee?> GetEmployeeAsync()
{
    Console.Write("\n\nInput Id of Employee: ");
    var id = Console.ReadLine();

    using var response = await client.GetAsync(path + "/" + id);
    Employee? employee = null;

    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        Error? error = await response.Content.ReadFromJsonAsync<Error>();
        Console.WriteLine($"Error: {error?.Message}");
    }
    else if(response.StatusCode == System.Net.HttpStatusCode.OK)
    {
        employee = await response.Content.ReadFromJsonAsync<Employee>();
        Console.WriteLine($"Finded Employee: {employee}");
    }

    return employee;
}

async Task AddEmployeeAsync()
{
    Console.WriteLine("\n\nAdd Employee:");
    Console.WriteLine(new string('-', 20));

    Console.Write("Input Name: ");
    string? name = Console.ReadLine();
    Console.Write("Input Age: ");
    string? age = Console.ReadLine();

    Employee employee = new() { Name = name!, Age = Int32.Parse(age!) };
    using var response = await client.PostAsJsonAsync(path, employee);

    Employee? employeeNew = await response.Content.ReadFromJsonAsync<Employee>();
    Console.WriteLine($"Adding Employee: {employeeNew}");
}

async Task EditEmployeeAsync()
{
    await GetAllAsync();
    var employee = await GetEmployeeAsync();

    Console.WriteLine("Edit Employee:");
    Console.WriteLine(new string('-', 20));

    Console.Write($"Edit Name ({employee.Name}): ");
    string name = Console.ReadLine();
    Console.Write($"Edit Age ({employee.Age}): ");
    string age = Console.ReadLine();

    employee.Name = name;
    employee.Age = Int32.Parse(age);

    using var response = await client.PutAsJsonAsync(path, employee);

    if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        Error? error = await response.Content.ReadFromJsonAsync<Error>();
        Console.WriteLine($"Error: {error?.Message}");
    }
    else if(response.StatusCode == System.Net.HttpStatusCode.OK)
    {
        Employee? employeeEdit = await response.Content.ReadFromJsonAsync<Employee>();
        Console.WriteLine($"Employee After Edit: {employeeEdit}");
    }
}

async Task DeleteEmployeeAsync()
{
    await GetAllAsync();

    Console.Write("\n\nInput Id of Employee for Delete: ");
    var id = Console.ReadLine();

    Employee? employee = await client.DeleteFromJsonAsync<Employee>(path + "/" + id);
    Console.WriteLine($"Employee {employee} deleted");
}