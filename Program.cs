using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => "Bank API running of sandy 🚀");

app.MapGet("/user/{name}", (string name) => "hello"+name);

app.MapGet("/user",()=> new {name = "sandeep" , age=28 ,city = "indore" });

app.MapPost("/user",()=> "item added successfully");

app.MapGet("/student/{id}", (int id) =>
{
    if (id == 1)
    {
        return Results.Ok(new { id=1 , name = "name" , city= "indore"});
    }
    return Results.NotFound(new { message="student is not found"});
});

app.MapPost("/add_student", (StudentRequest student) =>
{
    return Results.Created("/student/{student.name}", new
    {
        message= "student added successfully ok" ,
        name= student.Name ,
        age = student.Age
    });
});

app.MapControllers();

app.Run();

class StudentRequest
{
    public string? Name {get; set;}
    public string? Age {get; set;}
}