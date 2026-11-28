using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class UserRepository : GenericRepository<AppUser>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}