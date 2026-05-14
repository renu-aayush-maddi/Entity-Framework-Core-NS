namespace NotificationModelLibrary.Exceptions
{
    public class InvalidNotificationException : Exception
    {
        string message;

        public InvalidNotificationException(string msg)
        {
            message = msg;
        }

        public override string Message
        {
            get
            {
                return message;
            }
        }
    }
}