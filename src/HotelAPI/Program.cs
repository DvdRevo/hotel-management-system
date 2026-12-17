var builder = WebApplication.CreateBuilder(args);

// The connection string is never stored in appsettings.json.
// Set it with user-secrets (local) or the ConnectionStrings__DefaultConnection
// environment variable (Docker / servers). See the README.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Missing connection string 'DefaultConnection'. " +
        "Set it with 'dotnet user-secrets set ConnectionStrings:DefaultConnection \"...\"' " +
        "or the ConnectionStrings__DefaultConnection environment variable.");
}

// servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

// swagger
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Liveness probe for monitoring: GET /health -> "Healthy"
app.MapHealthChecks("/health");

app.Run();
