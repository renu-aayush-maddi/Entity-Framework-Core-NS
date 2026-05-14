using System.ComponentModel.DataAnnotations;
namespace NotificationModelLibrary
{
    public partial class User
    {
        [Key]
        public int Id {get;set;}
        public string Name {get;set;} = string.Empty;
        public string Email {get;set;} = string.Empty;
        public string PhoneNumber {get;set;} = string.Empty;


        // EF-CORE RELATIONSHIP
        public ICollection<Notification>? Notifications {get;set;}

    }
}

