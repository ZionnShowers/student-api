using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using student_api.Models;

namespace student_api.Repository
{
    public interface IStudentRepository
    {
        //Task<T> means "a T will be ready Later", once the Db answers
        Task<List<Student>> GetAllAsync();
        Task<Student> AddAsync(Student student);
    }
}