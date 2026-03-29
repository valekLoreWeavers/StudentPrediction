namespace WebApplication2.Models;

public class StudentRecord
{
    public int Id { get; set; }

    public float Age { get; set; }
    public string Sex { get; set; } = "";
    public float Medu { get; set; }
    public float Fedu { get; set; }
    public string Mjob { get; set; } = "";
    public string Fjob { get; set; } = "";
    public float StudyTime { get; set; }
    public float Failures { get; set; }
    public string Internet { get; set; } = "";
    public string Higher { get; set; } = "";
    public float Absences { get; set; }
    public float G1 { get; set; }
    public float G2 { get; set; }

    public float? PredictedG3 { get; set; }
}