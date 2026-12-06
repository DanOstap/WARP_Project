using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using WARP_Project.DTO.Interfaces;
using WARP_Project.Services;
using WARP_Project.Services.Context;
using WARP_Project.Services.Notes;
using WARP_Project.Services.UsersService;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
var connectionstring = builder.Configuration.GetConnectionString("pg");
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseNpgsql(connectionstring));
builder.Services.AddControllers();

builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<ITeacher, TeacherService>();
builder.Services.AddScoped<IStudent, StudentService>();
builder.Services.AddScoped<INote, NoteService>();
builder.Services.AddScoped<IComments, CommentsService>();
builder.Services.AddScoped<IRaport, Reports>();

var app = builder.Build();
app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
