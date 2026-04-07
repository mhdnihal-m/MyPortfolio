

namespace MyPortfolio.Application.Dtos
{
    public class ProjectsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TechStack { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GithubLink { get; set; } = string.Empty;
        public string LiveDemoLink { get; set; } = string.Empty;
    }
}
