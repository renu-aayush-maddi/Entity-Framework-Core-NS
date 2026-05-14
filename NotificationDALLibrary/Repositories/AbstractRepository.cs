using NotificationModelLibrary;
using NotificationDALLibrary.Interfaces;
using NotificationDALLibrary.Contexts;

namespace NotificationDALLibrary.Repositories
{
    public abstract class AbstractRepository<K,T>: IRepository<K,T> where T : class
    {

        protected NotificationContext context;

        public AbstractRepository()
        {
            context = new NotificationContext();
        }
        
        public virtual T Add(T item)
        {
            context.Add(item);
            context.SaveChanges();
            return item;
        }

        public abstract T? Get(K key);

        public virtual List<T> GetAll()
        {
            return context.Set<T>().ToList();
        }

        public virtual T? Update(K key,T item)
        {
            var oldItem = Get(key);

            if (oldItem == null)
                return null;

            context.Update(item);
            context.SaveChanges();
            return item;
        }

        public virtual T? Delete(K key)
        {
            var item = Get(key);

            if (item == null)
                return null;

            context.Remove(item);
            context.SaveChanges();
            return item;
        }

    }

}