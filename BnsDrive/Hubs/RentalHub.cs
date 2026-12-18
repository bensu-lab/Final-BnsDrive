using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BnsDrive.Hubs;

// Yönetici paneline anlık bildirim göndermek için SignalR Hub sınıfı.
// Sadece Admin rolündeki kullanıcılar bu hub'a bağlanarak canlı bildirimleri dinler.
[Authorize(Roles = "Admin")]
public class RentalHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
        await base.OnDisconnectedAsync(exception);
    }
}
