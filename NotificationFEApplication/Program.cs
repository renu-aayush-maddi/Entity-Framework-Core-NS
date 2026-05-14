using NotificationBLLibrary.Services;
using NotificationModelLibrary;

namespace NotificationFEApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NotificationService service = new NotificationService();
            UserService userService = new UserService();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== NOTIFICATION SYSTEM =====");
                Console.WriteLine("1.Add User");
                Console.WriteLine("2.View All Users");
                Console.WriteLine("3.Update User");
                Console.WriteLine("4.Delete User");
                Console.WriteLine("5.Send Email To All Users");
                Console.WriteLine("6.Send SMS To All Users");
                Console.WriteLine("7.View All Notifications");
                Console.WriteLine("8.Exit");
                Console.WriteLine("Enter Choice");

                int choice;

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid Choice");
                }

                switch (choice)
                {
                    case 1:
                        bool addResult = false;

                        while (!addResult)
                        {
                        User user = new User();

                        Console.WriteLine("Enter User Name : ");
                        user.Name = Console.ReadLine() ?? "";

                        Console.WriteLine("Enter Email : ");
                        user.Email = Console.ReadLine() ?? "";

                        Console.WriteLine("Enter Phone Number : ");
                        user.PhoneNumber = Console.ReadLine() ?? "";

                        addResult = userService.AddUser(user);

                        if (!addResult)
                            {
                                System.Console.WriteLine("-------------");
                                Console.WriteLine("Please Enter Valid Details Again");
                                System.Console.WriteLine("-----------------------------");
                            }
                            }
                        Console.WriteLine("-------------");
                        Console.WriteLine("User Added Successfully");
                        break;

                    case 2:

                        var users = userService.GetAllUsers();

                        if (users == null || users.Count == 0)
                        {
                            Console.WriteLine("No Users Available");
                            break;
                        }

                        Console.WriteLine("\n=== USERS LIST ===");
                        // LINQ Expression-1
                        var sortedUsers = users.OrderBy(u => u.Name);
                        foreach (var item in sortedUsers)
                        {
                            Console.WriteLine(item);
                            System.Console.WriteLine("-------------");
                        }
                        break;

                    case 3:

                        Console.WriteLine("Enter User Id");

                        int updateId;

                        while (!int.TryParse(Console.ReadLine(),out updateId))
                        {
                            Console.WriteLine("Invalid Id");
                        }

                        User updatedUser = new User();

                        updatedUser.Id = updateId;

                        Console.WriteLine("Enter New Name");
                        updatedUser.Name = Console.ReadLine() ?? "";

                        Console.WriteLine("Enter New Email");
                        updatedUser.Email = Console.ReadLine() ?? "";

                        Console.WriteLine("Enter New Phone Number");
                        updatedUser.PhoneNumber = Console.ReadLine() ?? "";

                        bool updateResult = userService.UpdateUser(updateId,updatedUser);

                        if (updateResult)
                        {
                            Console.WriteLine("User Updated Successfully");
                        }
                        else
                        {
                            Console.WriteLine("User Not Found");
                        }
                        break;

                    case 4:

                        Console.WriteLine("Enter User Id");

                        int deleteId;

                        while (!int.TryParse(Console.ReadLine(), out deleteId))
                        {
                            Console.WriteLine("Invalid Id");
                        }

                        bool deleteResult = userService.DeleteUser(deleteId);

                        if (deleteResult)
                        {
                            Console.WriteLine("User Deleted Successfully");
                        }
                        else
                        {
                            Console.WriteLine("User Not Found");
                        }
                        break;

                    case 5:

                        Console.WriteLine("Enter Email Message");

                        string emailMessage =
                            Console.ReadLine() ?? "";

                        service.SendNotificationToAll(1,emailMessage);
                        break;

                    case 6:

                        Console.WriteLine("Enter SMS Message");

                        string smsMessage =
                            Console.ReadLine() ?? "";

                        service.SendNotificationToAll(2,smsMessage);
                        break;

                    case 7:

                        var notifications = service.GetAllNotifications();

                        if (notifications == null || notifications.Count == 0)
                        {
                            Console.WriteLine("No Notifications Sent");
                            break;
                        }

                        Console.WriteLine("\n=== SENT NOTIFICATIONS ===");
                        // LINQ Expression-2
                        var latestNotifications = notifications.OrderByDescending(n => n.SentAt);
                        foreach (var item in latestNotifications)
                        {
                            Console.WriteLine(item);
                            Console.WriteLine("-------------");
                        }
                        break;

                    case 8:

                        running = false;
                        Console.WriteLine("Application Closed");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}