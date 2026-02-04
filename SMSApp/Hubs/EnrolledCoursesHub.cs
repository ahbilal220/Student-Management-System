using Microsoft.AspNetCore.SignalR;

namespace SMSApp.Hubs
{
    public class EnrolledCoursesHub : Hub
    {
        public Task JoinGroup(string rollNumber)
        {
            return Groups.AddToGroupAsync(Context.ConnectionId, rollNumber);
        }
    }
}
