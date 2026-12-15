using DosyaPortali.Hubs;
using DosyaPortali.Models;
using Microsoft.AspNetCore.SignalR;

namespace DosyaPortali.Services
{
    public class ActivityService
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<GeneralHub> _hub;

        public ActivityService(AppDbContext context, IHubContext<GeneralHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        public async Task LogAsync(string userName, string message)
        {
            var log = new ActivityLog
            {
                UserName = userName,
                Message = message,
                Created = DateTime.Now
            };

            _context.ActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            await _hub.Clients.All.SendAsync("onLog", new { userName = log.UserName, message = log.Message, created = log.Created });
        }
    }
}
