using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Api.Services
{
    public interface IProjectService
    {
        Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken);
        Task<Project> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<Project> CreateAsync(
            string name,
            string? description,
            CancellationToken cancellationToken);

        Task<Project?> UpdateAsync(
            int id,
            string name,
            string? description,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    }

    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _db;

        public ProjectService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Project>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _db.Project
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Project> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _db.Project
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<Project> CreateAsync(
            string name,
            string? description,
            CancellationToken cancellationToken)
        {
            var project = new Project
            {
                Name = name,
                Description = description
            };

            _db.Project.Add(project);
            await _db.SaveChangesAsync(cancellationToken);

            return project;
        }

        public async Task<Project?> UpdateAsync(
            int id,
            string name,
            string? description,
            CancellationToken cancellationToken)
        {
            var project = await _db.Project
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (project is null)
                return null;

            project.Name = name;
            project.Description = description;

            await _db.SaveChangesAsync(cancellationToken);
            return project;
        }

        // AW: This is a hard delete. Preferably I would do a soft delete with a IsDeleted bool column in Project table
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var project = await _db.Project
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (project is null)
                return false;

            _db.Project.Remove(project);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
