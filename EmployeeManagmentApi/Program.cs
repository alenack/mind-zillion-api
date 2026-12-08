using EmployeeManagementApi.Service.BusinessLayer;
using EmployeeManagementApi.Service.DataLayer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IEmployeeDataRepository, EmployeeDataRepository>();
builder.Services.AddScoped<IEmployeeBusinessService, EmployeeBusinessService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.WebHost.UseUrls("http://0.0.0.0:5268");
var app = builder.Build();

app.UseCors();
app.MapControllers();

app.Run();
