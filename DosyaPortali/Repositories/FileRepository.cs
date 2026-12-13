using DosyaPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Repositories
{
    public class FileRepository : GenericRepository<FileItem>
    {
        public FileRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<FileItem>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(f => f.Category)
                .Include(f => f.AppUser)
                .OrderByDescending(f => f.Created)
                .ToListAsync();
        }
    }
}