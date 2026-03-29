using Microsoft.ML;
using WebApplication2.Models;

namespace WebApplication2.Services;

public class StudentPredictionService : IStudentPredictionService
{
    private readonly IWebHostEnvironment _env;
    private readonly MLContext _mlContext;
    private PredictionEngine<StudentDataModel, StudentPrediction>? _predictionEngine;
    private readonly object _lock = new();

    public StudentPredictionService(IWebHostEnvironment env)
    {
        _env = env;
        _mlContext = new MLContext(seed: 1);
        EnsureModel();
    }

    public float Predict(StudentRecord student)
    {
        EnsureModel();

        var input = new StudentDataModel
        {
            age = student.Age,
            sex = student.Sex,
            Medu = student.Medu,
            Fedu = student.Fedu,
            Mjob = student.Mjob,
            Fjob = student.Fjob,
            studytime = student.StudyTime,
            failures = student.Failures,
            internet = student.Internet,
            higher = student.Higher,
            absences = student.Absences,
            G1 = student.G1,
            G2 = student.G2,

            school = "GP",
            address = "U",
            famsize = "GT3",
            Pstatus = "T",
            reason = "course",
            guardian = "mother",
            traveltime = 1,
            schoolsup = "no",
            famsup = "no",
            paid = "no",
            activities = "yes",
            nursery = "yes",
            romantic = "no",
            famrel = 4,
            freetime = 3,
            goout = 3,
            Dalc = 1,
            Walc = 1,
            health = 4,
            G3 = 0
        };

        var result = _predictionEngine!.Predict(input);
        return MathF.Round(result.PredictedG3, 2);
    }

    private void EnsureModel()
    {
        lock (_lock)
        {
            if (_predictionEngine != null)
                return;

            var dataPath = Path.Combine(_env.ContentRootPath, "Data", "student-mat.csv");

            if (!File.Exists(dataPath))
                throw new FileNotFoundException("Не знайдено файл Data/student-mat.csv");

            var data = _mlContext.Data.LoadFromTextFile<StudentDataModel>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ';',
                allowQuoting: true);

            var pipeline =
                _mlContext.Transforms.Categorical.OneHotEncoding(new[]
                {
                    new InputOutputColumnPair("schoolEncoded", nameof(StudentDataModel.school)),
                    new InputOutputColumnPair("sexEncoded", nameof(StudentDataModel.sex)),
                    new InputOutputColumnPair("addressEncoded", nameof(StudentDataModel.address)),
                    new InputOutputColumnPair("famsizeEncoded", nameof(StudentDataModel.famsize)),
                    new InputOutputColumnPair("PstatusEncoded", nameof(StudentDataModel.Pstatus)),
                    new InputOutputColumnPair("MjobEncoded", nameof(StudentDataModel.Mjob)),
                    new InputOutputColumnPair("FjobEncoded", nameof(StudentDataModel.Fjob)),
                    new InputOutputColumnPair("reasonEncoded", nameof(StudentDataModel.reason)),
                    new InputOutputColumnPair("guardianEncoded", nameof(StudentDataModel.guardian)),
                    new InputOutputColumnPair("schoolsupEncoded", nameof(StudentDataModel.schoolsup)),
                    new InputOutputColumnPair("famsupEncoded", nameof(StudentDataModel.famsup)),
                    new InputOutputColumnPair("paidEncoded", nameof(StudentDataModel.paid)),
                    new InputOutputColumnPair("activitiesEncoded", nameof(StudentDataModel.activities)),
                    new InputOutputColumnPair("nurseryEncoded", nameof(StudentDataModel.nursery)),
                    new InputOutputColumnPair("higherEncoded", nameof(StudentDataModel.higher)),
                    new InputOutputColumnPair("internetEncoded", nameof(StudentDataModel.internet)),
                    new InputOutputColumnPair("romanticEncoded", nameof(StudentDataModel.romantic))
                })
                .Append(_mlContext.Transforms.Concatenate(
                    "Features",
                    "schoolEncoded",
                    "sexEncoded",
                    "addressEncoded",
                    "famsizeEncoded",
                    "PstatusEncoded",
                    nameof(StudentDataModel.age),
                    nameof(StudentDataModel.Medu),
                    nameof(StudentDataModel.Fedu),
                    "MjobEncoded",
                    "FjobEncoded",
                    "reasonEncoded",
                    "guardianEncoded",
                    nameof(StudentDataModel.traveltime),
                    nameof(StudentDataModel.studytime),
                    nameof(StudentDataModel.failures),
                    "schoolsupEncoded",
                    "famsupEncoded",
                    "paidEncoded",
                    "activitiesEncoded",
                    "nurseryEncoded",
                    "higherEncoded",
                    "internetEncoded",
                    "romanticEncoded",
                    nameof(StudentDataModel.famrel),
                    nameof(StudentDataModel.freetime),
                    nameof(StudentDataModel.goout),
                    nameof(StudentDataModel.Dalc),
                    nameof(StudentDataModel.Walc),
                    nameof(StudentDataModel.health),
                    nameof(StudentDataModel.absences),
                    nameof(StudentDataModel.G1),
                    nameof(StudentDataModel.G2)
                ))
                .Append(_mlContext.Regression.Trainers.FastTree());

            var model = pipeline.Fit(data);
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<StudentDataModel, StudentPrediction>(model);
        }
    }
}