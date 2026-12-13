using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class UserFileRepository : GenericRepository<UserFile>
    {
        public UserFileRepository(AppDbContext context) : base(context)
        {
        }
    }
}
