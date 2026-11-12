using RHS.API.Endpoints.Portfolio.Profile;
using RHS.API.Endpoints.Portfolio.Project;
using RHS.API.Profiles;
using RHS.API.Utilities;
using RHS.Persistence;

Console.WriteLine("API starting...");
var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
Console.WriteLine("API starting... 2");
// åben Package Manager Console
// Add-Migration
// Name: Initial
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowBlazorClient", policy =>
//    {
//        policy.WithOrigins("http://localhost:5295")
//              .AllowAnyMethod()
//              .AllowAnyHeader();
//    });
//});

var app = builder.Build();
Console.WriteLine("API starting... 3");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger"))
        .ExcludeFromDescription();
    app.ApplyMigrations(); // Automatically apply migrations at startup in development
}
Console.WriteLine("API starting... 4");
//app.UseHttpsRedirection();

//app.UseCors("AllowBlazorClient");

app.UseRouting();

//app.UseAuthorization();

// Map endpoints
app.MapGetProfileRoutes();
app.MapGetProjectRoutes();
app.MapHealthChecks("/health");

Console.WriteLine("API started successfully.");
app.Run();

public partial class Program { }
