
using MDMS.Application;
using MDMS.Infrastructure;
using MDMS.Infrastructure.Persistence;
using MDMS.Infrastructure.Persistence.Seed;
using MDMS.API.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers.
builder.Services.AddControllers();

// Register Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register error handling.
builder.Services.AddProblemDetails();

// Register Application services.
builder.Services.AddApplication();

// Register Infrastructure and EF Core.
builder.Services.AddInfrastructure(
    builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Development database seeding.
    if (app.Configuration.GetValue<bool>("SeedDatabase"))
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await DatabaseSeeder.SeedAsync(context);
    }
}

app.MapControllers();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ready"
}));

if (args.Contains(
    "--provision-password",
    StringComparer.OrdinalIgnoreCase))
{
    if (!app.Environment.IsDevelopment())
    {
        Console.Error.WriteLine(
            "Password provisioning is restricted to Development.");

        Environment.ExitCode = 1;

        return;
    }

    var success =
        await PasswordProvisioning.RunAsync(
            app.Services);

    Environment.ExitCode = success ? 0 : 1;

    return;
}

app.Run();
