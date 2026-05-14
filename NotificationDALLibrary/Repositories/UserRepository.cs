using Npgsql;
using NotificationModelLibrary;
using NotificationDALLibrary.Contexts;

namespace NotificationDALLibrary.Repositories
{
    public class UserRepository : AbstractRepository<int,User>
    {
        public override User? Get(int key)
        {
            return context.Users.SingleOrDefault(u => u.Id == key);

        }
}
}


