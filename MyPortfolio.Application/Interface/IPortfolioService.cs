using MyPortfolio.Application.Dtos;

namespace MyPortfolio.Application.Interface;

public interface IPortfolioService
{
    Task<IEnumerable<ProjectsDto>> GetAllProjectsAsync();
    Task<IEnumerable<SkillsDto>> GetAllSkillsAsync();
    Task AddNewProjectAsync(ProjectsDto projectDto);
    Task<bool> SubmitContactFormAsync(ContactDto contactDto);
    Task<bool> UpdateProjectAsync(int id, ProjectsDto projectDto);
}