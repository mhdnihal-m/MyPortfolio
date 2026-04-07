using MyPortfolio.Domain.Entities;

namespace MyPortfolio.Domain.Interface
{
    public interface IPortfolioRepository
    {
        Task<IEnumerable<Projects>> GetProjectsAsync();
        Task<IEnumerable<Skills>>GetSkillsAsync();
        Task AddProjectAsync(Projects project);
        Task<bool> SaveContactAsync(Contact message);

        Task<Projects?> GetProjectByIdAsync(int id);
        Task UpdateProjectAsync(Projects project);
    }
}
    