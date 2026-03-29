using Microsoft.ML.Data;

namespace WebApplication2.Models;

public class StudentDataModel
{
    [LoadColumn(0)] public string school { get; set; } = "";
    [LoadColumn(1)] public string sex { get; set; } = "";
    [LoadColumn(2)] public float age { get; set; }
    [LoadColumn(3)] public string address { get; set; } = "";
    [LoadColumn(4)] public string famsize { get; set; } = "";
    [LoadColumn(5)] public string Pstatus { get; set; } = "";
    [LoadColumn(6)] public float Medu { get; set; }
    [LoadColumn(7)] public float Fedu { get; set; }
    [LoadColumn(8)] public string Mjob { get; set; } = "";
    [LoadColumn(9)] public string Fjob { get; set; } = "";
    [LoadColumn(10)] public string reason { get; set; } = "";
    [LoadColumn(11)] public string guardian { get; set; } = "";
    [LoadColumn(12)] public float traveltime { get; set; }
    [LoadColumn(13)] public float studytime { get; set; }
    [LoadColumn(14)] public float failures { get; set; }
    [LoadColumn(15)] public string schoolsup { get; set; } = "";
    [LoadColumn(16)] public string famsup { get; set; } = "";
    [LoadColumn(17)] public string paid { get; set; } = "";
    [LoadColumn(18)] public string activities { get; set; } = "";
    [LoadColumn(19)] public string nursery { get; set; } = "";
    [LoadColumn(20)] public string higher { get; set; } = "";
    [LoadColumn(21)] public string internet { get; set; } = "";
    [LoadColumn(22)] public string romantic { get; set; } = "";
    [LoadColumn(23)] public float famrel { get; set; }
    [LoadColumn(24)] public float freetime { get; set; }
    [LoadColumn(25)] public float goout { get; set; }
    [LoadColumn(26)] public float Dalc { get; set; }
    [LoadColumn(27)] public float Walc { get; set; }
    [LoadColumn(28)] public float health { get; set; }
    [LoadColumn(29)] public float absences { get; set; }
    [LoadColumn(30)] public float G1 { get; set; }
    [LoadColumn(31)] public float G2 { get; set; }

    [LoadColumn(32), ColumnName("Label")]
    public float G3 { get; set; }
}