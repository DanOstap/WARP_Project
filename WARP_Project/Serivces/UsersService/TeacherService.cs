using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WARP_Project.Properties.Models;
using WARP_Project.Properties.Models.Interfaces;
using WARP_Project.Serivce.Context;
using WARP_Project.ErrorMessage;
namespace WARP_Project.ErrorMessage;

public class TeacherService : ITeacher
{
    private readonly DataBaseMessage _err;
    private readonly DataBaseContext _context;
    public  TeacherService( DataBaseContext context)
    {
        _context = context;
    }

    public async Task<List<Teacher>> GetAll()
    {  
        if(_context.Teachers == null)
        {
            _err.MessageNull();
        }
        return  await _context.Teachers.ToListAsync();
    }

    public async Task<Teacher> GetById(int id)
    {
        try
        {
            if(_context.Teachers == null) _err.MessageNull();

            var target = await _context.Teachers.FindAsync(id) ;
            if (target == null) _err.MessageCantFindUser();
            return target;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
    
    public async Task<Teacher> CreateNew(Create_User_Teacher model)
    {
        Teacher target = new Teacher
        {
            Teacher_Email = model.Teacher_Email,
            Teacher_Password = model.Teacher_Password
        };
        _context.Teachers.Add(target);
        await _context.SaveChangesAsync();
        return target;
    }

    public async Task<List<Teacher>> GetByNameSubName(string name)
    {
        try
        {

            if(_context.Teachers == null) _err.MessageNull();
            var target = await _context.Teachers.Where(model => model.Teacher_Name == name || model.Teacher_SubName == name).ToListAsync();
            if(target == null) return null;
            return target;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Teacher> Delete(int id)
    {
        var target = await _context.Teachers.FindAsync(id);
        if (target == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

    _context.Teachers.Remove(target);
        await _context.SaveChangesAsync();
        return target ;
    }

    public async Task<Student> RemoveStudent(int id_student)
    {
        var target = await _context.Students.FindAsync(id_student);
        if (target == null) _err.MessageCantFindUser();
        _context.Students.Remove(target);
        await _context.SaveChangesAsync();
        return target;
    }

    public async Task<Teacher> UpdateData(int id,Teacher model)
    {
        if (id == null) _err.MessageCantFindUser();
        _context.Entry(model).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return model;
    }
}