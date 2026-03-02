var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new Employee() { Id = 12, Name = "Sammy", Age = 25});

app.Run();

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }
}
