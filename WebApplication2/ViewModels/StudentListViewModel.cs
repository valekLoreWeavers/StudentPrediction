using WebApplication2.Models;

namespace WebApplication2.ViewModels;

public class StudentListViewModel
{
    public List<StudentRecord> Students { get; set; } = new();
    public int TotalCount => Students.Count;
}