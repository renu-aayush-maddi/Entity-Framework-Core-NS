//partial class

namespace NotificationModelLibrary
{
    public partial class User
    {
    public override string ToString()
        {
            return $"Name : {Name}\nEmail : {Email}\nPhone Number : {PhoneNumber}";
        }
    }
}