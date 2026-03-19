using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ Order matters!

app.UseMiddleware<ErrorHandlingMiddleware>(); // 1️⃣ First
app.UseMiddleware<AuthMiddleware>();          // 2️⃣ Second
app.UseMiddleware<LoggingMiddleware>();       // 3️⃣ Last

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();