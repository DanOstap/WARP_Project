using Microsoft.EntityFrameworkCore;
using WARP_Project.Properties.Models;
using WARP_Project.Properties.Models.Interfaces;
using WARP_Project.Serivce.Context;

namespace WARP_Project.ErrorMessage;

public class StudentService : IStudent
{
    private readonly DataBaseMessage _err;
    private readonly DataBaseContext _context;

    public StudentService(DataBaseContext context)
    {
        _context = context;
    }
    
    public async Task<List<Student>> GetAll()
    {  
        if(_context.Students == null)
        {
            _err.MessageNull();
        }
        return  await _context.Students.ToListAsync();
    }
    
    public async Task<Student> GetById(int id)
    {
        try
        {
            if(_context.Teachers == null) _err.MessageNull();

            var target = await _context.Students.FindAsync(id) ;
            if (target == null) _err.MessageCantFindUser();
            return target;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
    
    public async Task<Student> CreateNew(Create_User_Student model)
    {
        Student target = new Student
        {
            Student_Email = model.Student_Email,
            Student_Password = model.Student_Password
        };
        _context.Students.Add(target);
        await _context.SaveChangesAsync();
        return target;
    }

    public async Task<List<Student>> GetByNameSubName(string name)
    {
        try
        {

            if(_context.Students == null) _err.MessageNull();
            var target = await _context.Students.Where(model => model.Student_Name == name || model.Student_SubName == name).ToListAsync();
            if(target == null) return null;
            return target;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Student> Delete(int id)
    {
        var target = await _context.Students.FindAsync(id);
        if (target == null)
        {
            _err.MessageCantFindUser();
            return null;
        }

    _context.Students.Remove(target);
        await _context.SaveChangesAsync();
        return target ;
    }
    

    public async Task<Student> UpdateData(int id,Student model)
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