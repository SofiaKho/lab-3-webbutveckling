using System.ComponentModel.DataAnnotations;

namespace CvProfile.Web.Models;

public class CvProfile
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(600)]
    public string Summary { get; set; } = string.Empty;

    public List<ProjectItem> Projects { get; set; } = new();
    public List<Skill> Skills { get; set; } = new();
}
