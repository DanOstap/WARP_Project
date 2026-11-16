namespace WARP_Project.Properties.Models.Interfaces;

public interface ITeacher
{
    public Task<List<Teacher>> GetAll();
    public Task<Teacher> GetById(int id);
    public Task<Teacher> CreateNew(Create_User_Teacher model);
    public Task<List<Teacher>> GetByNameSubName(string name);
    public Task<Teacher> Delete(int id);
    public Task<Student> RemoveStudent(int id_student);
    public Task<Teacher> UpdateData(int id, Teacher model);
}