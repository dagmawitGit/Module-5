namespace TmsApi.Dtos;

public class UpdateStudentDto
{
    public string Name { get; set; } = "";
    public decimal GPA { get; set; }
    public DateTime LastUpdated { get; set; }
   
}