namespace NotificationModelLibrary.Exceptions
{
    public class InvalidUserException : Exception
    {
        string message;

        public InvalidUserException(string msg)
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