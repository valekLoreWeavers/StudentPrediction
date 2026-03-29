using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services;

namespace WebApplication2.Controllers;

public class PredictionController : Controller
{
    private readonly IStudentRepository _repository;
    private readonly IStudentPredictionService _predictionService;

    public PredictionController(
        IStudentRepository repository,
        IStudentPredictionService predictionService)
    {
        _repository = repository;
        _predictionService = predictionService;
    }

    public IActionResult Index()
    {
        var students = _repository.GetAll();
        return View(students);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PredictAll()
    {
        var students = _repository.GetAll();

        foreach (var student in students)
        {
            student.PredictedG3 = _predictionService.Predict(student);
            _repository.Update(student);
        }

        return RedirectToAction(nameof(Result));
    }

    public IActionResult Result()
    {
        var students = _repository.GetAll();
        return View(students);
    }
}