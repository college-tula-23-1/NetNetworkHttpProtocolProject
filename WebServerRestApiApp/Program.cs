using WebServerRestApiApp;

int globalId = 1;
List<Employee> employees = new()
{
    new(){ Id = globalId++, Name = "Sammy", Age = 25 },
    new(){ Id = globalId++, Name = "Jimmy", Age = 32 },
    new(){ Id = globalId++, Name = "Tommy", Age = 19 },
    new(){ Id = globalId++, Name = "Bobby", Age = 29 },
};

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string apiPath = "/api/data";

app.MapGet(apiPath, () => employees);

app.MapGet(apiPath + "/{id}", (int id) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null) 
        return Results.NotFound(
            new { message = "Employee not found" });

    return Results.Json(employee);
});

app.MapPost(apiPath, (Employee e) =>
{
    e.Id = globalId++;
    employees.Add(e);
    return e;
});

app.MapPut(apiPath, (Employee ep) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == ep.Id);

    if (employee is null)
        return Results.NotFound(
            new { message = "Employee not found" });

    employee.Name = ep.Name;
    employee.Age = ep.Age;

    return Results.Json(employee);
});

app.MapDelete(apiPath + "/{id}", (int id) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
        return Results.NotFound(
            new { message = "Employee not found" });

    employees.Remove(employee);

    return Results.Json(employee);
});

app.Run();
