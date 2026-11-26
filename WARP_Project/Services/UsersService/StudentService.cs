using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.UsersEntity;
using WARP_Project.ErrorMessage;
using WARP_Project.Services.Context;

namespace WARP_Project.Services.UsersService;

public class StudentService : IStudent
{
    private readonly DataBaseMessage _err = new();
    private readonly DataBaseContext _context;
    private readonly PasswordHasher<Student> _passwordHasher = new();

    public StudentService(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAll()
    {
        return await _context.Students.ToListAsync();
    }

    public async Task<Student?> GetById(int id)
    {
        try
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) _err.MessageCantFindUser();
            return student;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<Student> CreateNew(Create_User_Student model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var student = new Student
        {
            Student_Email = model.Student_Email
        };
        student.Student_Password = _passwordHasher.HashPassword(student, model.Student_Password);

        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<List<Student>> GetByNameOrSurname(string name)
    {
        try
        {
            return await _context.Students
                .Where(student => student.Student_Name == name || student.Student_Surname == name)
                .ToListAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Student?> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateData(int id, Student model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var existing = await _context.Students.FindAsync(id);
        if (existing == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

        existing.Student_Name = model.Student_Name;
        existing.Student_Surname = model.Student_Surname;
        existing.Student_Group_Id = model.Student_Group_Id;
        existing.Student_Email = model.Student_Email;
        if (!string.IsNullOrWhiteSpace(model.Student_Password))
        {
            existing.Student_Password = _passwordHasher.HashPassword(existing, model.Student_Password);
        }

        await _context.SaveChangesAsync();
        return existing;
    }
}
