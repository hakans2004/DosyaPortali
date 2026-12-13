using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DosyaPortali.Hubs
{
    [Authorize(Roles = "Admin")]
    public class GeneralHub : Hub
    {
    }
}
