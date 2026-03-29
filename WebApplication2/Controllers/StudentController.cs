using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentRepository _repository;

    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var vm = new StudentListViewModel
        {
            Students = _repository.GetAll()
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new StudentCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentCreateViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var student = new StudentRecord
        {
            Age = vm.Age,
            Sex = vm.Sex,
            Medu = vm.Medu,
            Fedu = vm.Fedu,
            Mjob = vm.Mjob,
            Fjob = vm.Fjob,
            StudyTime = vm.StudyTime,
            Failures = vm.Failures,
            Internet = vm.Internet,
            Higher = vm.Higher,
            Absences = vm.Absences,
            G1 = vm.G1,
            G2 = vm.G2
        };

        _repository.Add(student);

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Details(int id)
    {
        var student = _repository.GetById(id);

        if (student == null)
            return NotFound();

        return View(student);
    }
}