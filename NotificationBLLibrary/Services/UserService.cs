using NotificationDALLibrary.Repositories;
using NotificationModelLibrary;
using NotificationModelLibrary.Exceptions;

namespace NotificationBLLibrary.Services
{
    public class UserService
    {
        UserRepository userRepository;

        public UserService()
        {
            userRepository = new UserRepository();
        }

        public bool AddUser(User user)
        {   
            try
            {   
            if (string.IsNullOrWhiteSpace(user.Name))
            {
                throw new InvalidUserException("Invalid Name");
            }

            try
            {
                var email = new System.Net.Mail.MailAddress(user.Email);

                if (email.Address != user.Email)
                {
                    throw new InvalidUserException("Invalid Email");
                }
            }
            catch
            {
                throw new InvalidUserException("Invalid Email");
            }

            if (string.IsNullOrWhiteSpace(user.PhoneNumber) || user.PhoneNumber.Length != 10)
            {
                throw new InvalidUserException("Invalid Phone Number");
            }

            userRepository.Add(user);
            return true;
            }
            catch (InvalidUserException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<User> GetAllUsers()
        {
            return userRepository.GetAll();
        }

        public bool UpdateUser(int id,User updatedUser)
        {
            if (string.IsNullOrWhiteSpace(updatedUser.Email) || !updatedUser.Email.Contains("@"))
            {
                throw new InvalidUserException("Invalid Email");
            }

            if (updatedUser.PhoneNumber.Length != 10)
            {
                throw new InvalidUserException("Invalid Phone Number");
            }

            var result =userRepository.Update(id,updatedUser);

            return result != null;
        }

        public bool DeleteUser(int id)
        {
            var result = userRepository.Delete(id);
            return result != null;
        }

        public User? GetUserById(int id)
        {
            return userRepository.Get(id);
        }
    }
}