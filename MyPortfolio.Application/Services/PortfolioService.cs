using MyPortfolio.Application.Dtos;
using MyPortfolio.Application.Interface;
using MyPortfolio.Domain.Entities;
using MyPortfolio.Domain.Interface;

namespace MyPortfolio.Application.Services;

public class PortfolioService(IPortfolioRepository repo) : IPortfolioService
{
    private readonly IPortfolioRepository _Repo = repo ?? throw new ArgumentNullException(nameof(repo));

    public async Task<IEnumerable<ProjectsDto>> GetAllProjectsAsync()
    {
        var projects = await _Repo.GetProjectsAsync();
        return projects.Select(p => new ProjectsDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            TechStack = p.TechStack,
            ImageUrl = p.ImageUrl,
            GithubLink = p.GithubLink,
            LiveDemoLink = p.LiveDemoLink
        });
    }

    public async Task<IEnumerable<SkillsDto>> GetAllSkillsAsync()
    {
        var skills = await _Repo.GetSkillsAsync();
        return skills.Select(s => new SkillsDto
        {
            Id = s.Id,
            Name = s.Name,
            IconUrl = s.IconUrl
        });
    }

    public async Task AddNewProjectAsync(ProjectsDto dto)
    {
        var project = new Projects
        {
            Title = dto.Title,
            Description = dto.Description,
            TechStack = dto.TechStack,
            ImageUrl = dto.ImageUrl,
            GithubLink = dto.GithubLink,
            LiveDemoLink = dto.LiveDemoLink
        };
        await _Repo.AddProjectAsync(project);
    }

    public async Task<bool> SubmitContactFormAsync(ContactDto dto)
    {
        var contact = new Contact
        {
            Name = dto.Name,
            Email = dto.Email,
            Message = dto.Message,
            SentAt = DateTime.UtcNow
        };
        return await _Repo.SaveContactAsync(contact);
    }

    public async Task<bool> UpdateProjectAsync(int id, ProjectsDto projectDto)
    {
        // 1. Get the existing project from repository
        var existingProject = await _Repo.GetProjectByIdAsync(id);
        if (existingProject == null) return false;

        // 2. Map updated values from DTO to Entity
        existingProject.Title = projectDto.Title;
        existingProject.Description = projectDto.Description;
        existingProject.ImageUrl = projectDto.ImageUrl;
        existingProject.GithubLink = projectDto.GithubLink;
        // existingProject.TechStack = projectDto.TechStack; // Add if you have this field

        // 3. Save changes via repository
        await _Repo.UpdateProjectAsync(existingProject);
        return true;
    }
}