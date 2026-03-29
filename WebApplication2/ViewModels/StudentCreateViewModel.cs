using System.ComponentModel.DataAnnotations;

namespace WebApplication2.ViewModels;

public class StudentCreateViewModel
{
    [Range(15, 22)]
    public float Age { get; set; }

    [Required]
    public string Sex { get; set; } = "";

    [Range(0, 4)]
    public float Medu { get; set; }

    [Range(0, 4)]
    public float Fedu { get; set; }

    [Required]
    public string Mjob { get; set; } = "";

    [Required]
    public string Fjob { get; set; } = "";

    [Range(1, 4)]
    public float StudyTime { get; set; }

    [Range(0, 4)]
    public float Failures { get; set; }

    [Required]
    public string Internet { get; set; } = "";

    [Required]
    public string Higher { get; set; } = "";

    [Range(0, 93)]
    public float Absences { get; set; }

    [Range(0, 20)]
    public float G1 { get; set; }

    [Range(0, 20)]
    public float G2 { get; set; }
}