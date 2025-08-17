using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddStudentAsync(Student student)
        {
            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _unitOfWork.Students.GetAllAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _unitOfWork.Students.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Student>> GetStudentsOlderThanAsync(int age)
        {
            return await _unitOfWork.Students.FindAsync(s => s.Age > age);
        }

        public async Task<IEnumerable<Student>> SearchByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<Student>();
            }

            string lowerName = name.ToLowerInvariant();
            IEnumerable<Student> all = await _unitOfWork.Students.GetAllAsync();

            List<Student> results = all
                .Where(s =>
                    (s.FirstName != null && s.FirstName.ToLowerInvariant().Contains(lowerName)) ||
                    (s.LastName != null && s.LastName.ToLowerInvariant().Contains(lowerName)))
                .ToList();

            return results;
        }

        public async Task<int> GetCountAsync()
        {
            IEnumerable<Student> all = await _unitOfWork.Students.GetAllAsync();
            int count = all.Count();
            return count;
        }
    }
}
