using student_api.Models;

namespace student_api.Services
{
    public interface IStudentServices
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> CreateAsync(Student student);
    }
}