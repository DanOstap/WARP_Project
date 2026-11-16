namespace WARP_Project.Properties.Models.Interfaces;

public interface IStudent
{
    public Task<List<Student>> GetAll();
    public Task<Student> GetById(int id);
    public Task<Student> CreateNew(Create_User_Student model);
    public Task<List<Student>> GetByNameSubName(string name);
    public Task<Student> Delete(int id);
    public Task<Student> UpdateData(int id, Student model);
}