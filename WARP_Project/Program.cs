using Microsoft.EntityFrameworkCore;
using WARP_Project.ErrorMessage;
using WARP_Project.Properties.Models.Interfaces;
using WARP_Project.Serivce.Context;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Configuration.GetConnectionString("pg");
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ConnectionStrings")));
builder.Services.AddControllers();

builder.Services.AddScoped<ITeacher, TeacherService>();
builder.Services.AddScoped<IStudent, StudentService>();

var app = builder.Build();
app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
