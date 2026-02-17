using System.ComponentModel.DataAnnotations;

namespace CvProfile.Web.Models;

public class ProjectItem
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Description { get; set; } = string.Empty;

    [StringLength(120)]
    public string? TechStack { get; set; }

    [Url]
    public string? RepoUrl { get; set; }
}
