var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/form", async(HttpContext context) =>
{
    var form = context.Request.Form;
    string? name = form["name"];
    string? age = form["age"];
    string? email = form["email"];

    string responseContent = $"Name: {name}, Age: {age}, Email: {email}";
    await context.Response.WriteAsync(responseContent);
});

app.MapPost("/image", async (HttpContext context) =>
{
    var uploadsImages = $"{Directory.GetCurrentDirectory()}/uploads";
    Directory.CreateDirectory(uploadsImages);
    
    string imageName = Guid.NewGuid().ToString();
    using(var imageStream = new FileStream($"{uploadsImages}/{imageName}.jpg", FileMode.Create))
    {
        await context.Request.Body.CopyToAsync(imageStream);
    }

    await context.Response.WriteAsync("Image dounloading");
});

app.MapPost("/files", async (HttpContext context) =>
{
    IFormFileCollection files = context.Request.Form.Files;
    var uploadsFiles = $"{Directory.GetCurrentDirectory()}/uploads";

    foreach(var file in files)
    {
        string filePath = $"{uploadsFiles}/{file.FileName}";
        using(var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }
    }

    await context.Response.WriteAsync("All files downloads");
});

app.MapPost("/mixed", async (HttpContext context) =>
{
    var form = context.Request.Form;

    string? name = form["name"];
    string? age = form["age"];
    var married = form["married"];

    IFormFileCollection files = form.Files;
    var uploadsFiles = $"{Directory.GetCurrentDirectory()}/uploads";

    return married;

});

app.Run();
