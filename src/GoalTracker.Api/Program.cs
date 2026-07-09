using System.Text.Json.Serialization;
using Dapper;
using FluentValidation;
using GoalTracker.Api.Common;
using GoalTracker.Api.Data;
using GoalTracker.Api.Data.Repositories;

SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<TeamRepository>();
builder.Services.AddScoped<MemberRepository>();
builder.Services.AddScoped<GoalRepository>();
builder.Services.AddScoped<CheckInRepository>();
builder.Services.AddScoped<OverviewRepository>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    var connectionString = app.Configuration.GetConnectionString("GoalTracker")
        ?? throw new InvalidOperationException("Connection string 'GoalTracker' is not configured.");
    await DbInitializer.InitializeAsync(connectionString);
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Exposed so WebApplicationFactory<Program> can bootstrap the app for integration tests.
public partial class Program;
