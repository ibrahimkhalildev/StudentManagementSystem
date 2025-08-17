using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<IEnumerable<Student>> GetStudentsOlderThanAsync(int age);
        Task<Student> GetByIdAsync(int id);
        Task AddStudentAsync(Student student);
        Task<IEnumerable<Student>> SearchByNameAsync(string name);
        Task<int> GetCountAsync();
    }
}
