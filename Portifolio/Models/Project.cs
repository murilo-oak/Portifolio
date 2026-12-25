namespace Portifolio.Models;

public class Project
{
    public string Title { get; set; } = "";
    public string Studio { get; set; } = "";
    public int Year { get; set; }
    public string Role { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Contributions { get; set; } = [];
    public string Cover { get; set; } = "";
    public string Link { get; set; } = "";
}