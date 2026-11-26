using System.Text.Json.Serialization;
using ClaimsPlatform.Api.Claims;
using ClaimsPlatform.Api.Data;
using ClaimsPlatform.Api.Errors;
using ClaimsPlatform.Api.Exposure;
using ClaimsPlatform.Api.Messaging;
using ClaimsPlatform.Api.Seeding;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ClaimsDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ClaimsDatabase")
        ?? throw new InvalidOperationException("Connection string 'ClaimsDatabase' is missing.");

    options.UseNpgsql(connectionString);
});

builder.Services.Configure<KafkaOptions>(
    builder.Configuration.GetSection(KafkaOptions.SectionName));

builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();
builder.Services.AddHostedService<KafkaConsumerHostedService>();

builder.Services.AddScoped<ClaimService>();
builder.Services.AddScoped<ExposureService>();

builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

await PolicySeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
