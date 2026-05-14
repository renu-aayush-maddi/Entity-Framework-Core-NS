using NotificationBLLibrary.Interfaces;
using NotificationModelLibrary;

namespace NotificationBLLibrary.NotificationSenders
{
    internal class SmsNotificationSender: INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("\n===== SMS NOTIFICATION =====");

            Console.WriteLine($"To : {user.PhoneNumber}");

            Console.WriteLine($"Message : {notification.Message}");

            Console.WriteLine($"Sent Date : {notification.SentAt}");

            Console.WriteLine("==============================");
        }
    }
}