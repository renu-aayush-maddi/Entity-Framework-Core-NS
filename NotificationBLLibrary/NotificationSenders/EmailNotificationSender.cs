using NotificationBLLibrary.Interfaces;
using NotificationModelLibrary;

namespace NotificationBLLibrary.NotificationSenders
{
    internal class EmailNotificationSender: INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("\n===== EMAIL NOTIFICATION =====");

            Console.WriteLine($"To : {user.Email}");

            Console.WriteLine($"Message : {notification.Message}");

            Console.WriteLine($"Sent Date : {notification.SentAt}");

            Console.WriteLine("===============================");
        }
    }
}