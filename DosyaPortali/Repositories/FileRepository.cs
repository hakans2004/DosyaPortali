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

        public async Task<List<FileItem>> GetLatestPublicAsync(int count)
        {
            return await _dbSet
                .Include(f => f.Category)
                .Include(f => f.AppUser)
                .Where(f => f.IsPublic && f.IsActive)
                .OrderByDescending(f => f.Created)
                .Take(count)
                .ToListAsync();
        }

        public async Task<bool> CanViewAsync(FileItem file, int userId)
        {
            if (file.AppUserId == userId)
            {
                return true;
            }

            return file.IsActive && (file.IsPublic ||
                await _context.UserFiles.AnyAsync(u => u.FileItemId == file.Id && u.AppUserId == userId));
        }

        public async Task<List<FileItem>> GetForUserAsync(int userId)
        {
            return await _dbSet
                .Include(f => f.Category)
                .Include(f => f.AppUser)
                .Where(f => f.AppUserId == userId ||
                    (f.IsActive && (f.IsPublic || _context.UserFiles.Any(u => u.FileItemId == f.Id && u.AppUserId == userId))))
                .OrderByDescending(f => f.Created)
                .ToListAsync();
        }
    }
}