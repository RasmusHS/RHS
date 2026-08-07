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

// åben Package Manager Console
// Add-Migration
// Name: Initial
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations(); // Automatically apply migrations at startup in development
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// Map endpoints
app.MapGetProfileRoutes(builder.Services);
app.MapGetProjectRoutes(builder.Services);

//Console.WriteLine("API started successfully.");
app.Run();

public partial class Program { }
