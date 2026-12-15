using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class SettingRepository : GenericRepository<SiteSetting>
    {
        public SettingRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<SiteSetting> GetAsync()
        {
            return (await GetByIdAsync(1))!;
        }
    }
}
