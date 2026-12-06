using Microsoft.EntityFrameworkCore;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.UsersEntity;
using WARP_Project.ErrorMessage;
using WARP_Project.Services.Context;

namespace WARP_Project.Services.UsersService;

public class TeacherService : ITeacher
{
    private readonly DataBaseMessage _err = new();
    private readonly DataBaseContext _context;
    private readonly PasswordService _passwordService;

    public TeacherService(DataBaseContext context, PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<List<Teacher>> GetAll()
    {
        return await _context.Teachers.ToListAsync();
    }

    public async Task<Teacher?> GetById(int id)
    {
        try
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) _err.MessageCantFindUser();
            return teacher;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<Teacher> CreateNew(Create_User_Teacher model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var teacher = new Teacher
        {
            Teacher_Email = model.Teacher_Email,
            Teacher_Subname = model.Teacher_SubName,
            Teacher_Name = model.Teacher_Name
        };
        teacher.Teacher_Password = await _passwordService.GenerateNewPassword();

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
        return teacher;
    }

    public async Task<List<Teacher>> GetByNameOrSurname(string name)
    {
        try
        {
            var pattern = $"%{name.Trim()}%";
            return await _context.Teachers
                .Where(teacher => teacher.Teacher_Name == name || teacher.Teacher_Subname == name)
                .ToListAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Teacher?> Delete(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync();
        return teacher;
    }

    public async Task<Student?> RemoveStudent(int studentId)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Teacher?> UpdateData(int id, Teacher model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var existing = await _context.Teachers.FindAsync(id);
        if (existing == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

        existing.Teacher_Name = model.Teacher_Name;
        existing.Teacher_Subname = model.Teacher_Subname;
        existing.Teacher_Subject_Name = model.Teacher_Subject_Name;
        existing.Teacher_Email = model.Teacher_Email;
        if (!string.IsNullOrWhiteSpace(model.Teacher_Password))
        {
            existing.Teacher_Password = await _passwordService.GenerateNewPassword();
        }

        await _context.SaveChangesAsync();
        return existing;
    }
}
