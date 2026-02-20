using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(
        "server=localhost;database=ExpenseTrackerDb;user=root;password=Grazitti$123",
        new MySqlServerVersion(new Version(8, 0, 34))
    )
);


builder.Services.AddScoped<INotificationService, EmailNotificationService>();
builder.Services.AddScoped<INotificationService, PushNotificationService>();

var app = builder.Build();

app.UseExceptionHandler("/error");

app.MapControllers();

app.Run();
