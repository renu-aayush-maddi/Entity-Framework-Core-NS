using Microsoft.EntityFrameworkCore;
using NotificationModelLibrary;
using NotificationDALLibrary.Contexts;

namespace NotificationDALLibrary.Repositories
{
    public class NotificationRepository : AbstractRepository<int, Notification>
    {
        public override Notification? Get(int key)
        {
            return context.Notifications.Include(n => n.User).SingleOrDefault(n => n.Id == key);
        }

        public override List<Notification> GetAll()
        {
            var notifications = context.Notifications.Include(n => n.User).ToList();

            foreach (var item in notifications)
            {
                item.RecipientName = item.User?.Name ?? "";
            }

            return notifications;
        }
    }
}