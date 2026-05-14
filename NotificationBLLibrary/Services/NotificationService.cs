using NotificationBLLibrary.Interfaces;
using NotificationBLLibrary.NotificationSenders;
using NotificationDALLibrary.Repositories;
using NotificationModelLibrary;
using NotificationModelLibrary.Exceptions;

namespace NotificationBLLibrary.Services
{
    public class NotificationService
    {
        NotificationRepository notificationRepository;
        UserService userService;
        public NotificationService()
        {
            notificationRepository = new NotificationRepository();
            userService = new UserService();
        }

        public List<Notification> GetAllNotifications()
        {
            return notificationRepository.GetAll();
        }

        public void SendNotification(int userId,int typeChoice,string message)
        {
            try
            {
                User? user = userService.GetUserById(userId);

                if (user == null)
                {
                    throw new InvalidUserException("User Not Found");
                }

                if (string.IsNullOrWhiteSpace(message))
                {
                    throw new InvalidNotificationException("Message Cannot Be Empty");
                }

                if (message.Length < 5)
                {
                    throw new InvalidNotificationException("Message Should Contain Minimum 5 Characters");
                }

                Notification notification = new Notification();

                notification.Message = message;

                notification.SentAt = DateTime.Now;

                INotificationSender sender;

                if (typeChoice == 1)
                {
                    notification.Type = "EMAIL";

                    sender = new EmailNotificationSender();
                }
                else if (typeChoice == 2)
                {
                    if (message.Length > 160)
                    {
                        throw new InvalidNotificationException("SMS Cannot Exceed 160 Characters");
                    }

                    notification.Type = "SMS";
                    sender = new SmsNotificationSender();
                }
                else
                {
                    throw new InvalidNotificationException("Invalid Notification Type");
                }

                notification.UserId = user.Id;
                sender.Send(user, notification);
                notificationRepository.Add(notification);

                Console.WriteLine("Notification Saved Successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SendNotificationToAll(int typeChoice,string message)
        {
            var users = userService.GetAllUsers();

            if (users == null || users.Count == 0)
            {
                throw new InvalidUserException("No Users Found");
            }

            foreach (var item in users)
            {
                SendNotification(item.Id,typeChoice,message);
            }
        }
    }
}