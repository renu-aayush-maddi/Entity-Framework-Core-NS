using NotificationModelLibrary;

namespace NotificationBLLibrary.Interfaces
{
    internal interface INotificationSender
    {
        void Send(User user,Notification notification);
    }
}
