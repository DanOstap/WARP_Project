using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.DTO.Interfaces;

public interface ITeacher
{
    Task<List<Teacher>> GetAll();
    Task<Teacher?> GetById(int id);
    Task<Teacher> CreateNew(Create_User_Teacher model);
    Task<List<Teacher>> GetByNameOrSurname(string name);
    Task<Teacher?> Delete(int id);
    Task<Student?> RemoveStudent(int studentId);
    Task<Teacher?> UpdateData(int id, Teacher model);
}
