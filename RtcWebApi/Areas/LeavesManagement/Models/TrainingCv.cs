using System.ComponentModel.DataAnnotations;

public class TrainingCv
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = null!;

    public string Qualifications { get; set; } = "";
    public string Experience { get; set; } = "";
    public string ContactDetails { get; set; } = "";
}
