using System.ComponentModel.DataAnnotations;

namespace CvProfile.Web.Models;

public class Skill
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Level { get; set; } = 3;
}




