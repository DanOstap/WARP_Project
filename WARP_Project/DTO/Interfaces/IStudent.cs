using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.DTO.Interfaces;

public interface IStudent
{
    Task<List<Student>> GetAll();
    Task<Student?> GetById(int id);
    Task<Student> CreateNew(Create_User_Student model);
    Task<List<Student>> GetByNameOrSurname(string name);
    Task<Student?> Delete(int id);
    Task<Student?> UpdateData(int id, Student model);
}
