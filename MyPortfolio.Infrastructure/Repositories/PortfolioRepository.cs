using Microsoft.EntityFrameworkCore;
using MyPortfolio.Domain.Entities;
using MyPortfolio.Domain.Interface;
using Portfolio.Infrastructure.Data;

namespace MyPortfolio.Infrastructure.Repositories
{
    public class PortfolioRepository(AppDbContext context) : IPortfolioRepository
    {
        private readonly AppDbContext _Context = context?? throw new ArgumentNullException(nameof(context));
        public async Task<IEnumerable<Projects>> GetProjectsAsync()
        {
         return await _Context.Projects.ToListAsync();
        }

        public async Task<IEnumerable<Skills>>GetSkillsAsync()
        {
            return await _Context.Skills.ToListAsync();
        }
        public async Task AddProjectAsync(Projects project)
        {
            await _Context.Projects.AddAsync(project);
            await _Context.SaveChangesAsync();
        }

        public async Task<bool> SaveContactAsync(Contact message)
        {
            await _Context.Messages.AddAsync(message);
            
            return await _Context.SaveChangesAsync() > 0;
        }
        public async Task<Projects?> GetProjectByIdAsync(int id)
        {
            return await _Context.Projects.FindAsync(id);
        }

        public async Task UpdateProjectAsync(Projects project)
        {
            _Context.Projects.Update(project);
            await _Context.SaveChangesAsync();
        }
    }

}
