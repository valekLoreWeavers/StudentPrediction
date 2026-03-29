using Microsoft.ML.Data;

namespace WebApplication2.Models;

public class StudentPrediction
{
    [ColumnName("Score")]
    public float PredictedG3 { get; set; }
}
