using System.Text.Json;
using WebApplication2.Models;

namespace WebApplication2.Services;

public class JsonStudentRepository : IStudentRepository
{
    private readonly string _filePath;
    private readonly object _lock = new();

    public JsonStudentRepository(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);

        _filePath = Path.Combine(dataDir, "students.json");

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public List<StudentRecord> GetAll()
    {
        lock (_lock)
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<StudentRecord>>(json) ?? new List<StudentRecord>();
        }
    }

    public StudentRecord? GetById(int id)
    {
        return GetAll().FirstOrDefault(x => x.Id == id);
    }

    public void Add(StudentRecord student)
    {
        lock (_lock)
        {
            var students = GetAll();
            student.Id = students.Count == 0 ? 1 : students.Max(x => x.Id) + 1;
            students.Add(student);

            var json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }

    public void Update(StudentRecord student)
    {
        lock (_lock)
        {
            var students = GetAll();
            var existing = students.FirstOrDefault(x => x.Id == student.Id);

            if (existing == null)
                return;

            existing.Age = student.Age;
            existing.Sex = student.Sex;
            existing.Medu = student.Medu;
            existing.Fedu = student.Fedu;
            existing.Mjob = student.Mjob;
            existing.Fjob = student.Fjob;
            existing.StudyTime = student.StudyTime;
            existing.Failures = student.Failures;
            existing.Internet = student.Internet;
            existing.Higher = student.Higher;
            existing.Absences = student.Absences;
            existing.G1 = student.G1;
            existing.G2 = student.G2;
            existing.PredictedG3 = student.PredictedG3;

            var json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }
}