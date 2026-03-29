using WebApplication2.Models;

namespace WebApplication2.Services;

public interface IStudentPredictionService
{
    float Predict(StudentRecord student);
}