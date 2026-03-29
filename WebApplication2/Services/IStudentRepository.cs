using WebApplication2.Models;

namespace WebApplication2.Services;

public interface IStudentRepository
{
    List<StudentRecord> GetAll();
    StudentRecord? GetById(int id);
    void Add(StudentRecord student);
    void Update(StudentRecord student);
}