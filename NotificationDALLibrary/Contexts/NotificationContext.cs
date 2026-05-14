using Microsoft.EntityFrameworkCore;
using NotificationModelLibrary;

namespace NotificationDALLibrary.Contexts
{
    public class NotificationContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5469;Database=Notifications;Username=postgres;Password=aayush05");
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(u =>
            {
                u.HasKey(u => u.Id).HasName("PK_User_Id");
                u.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
                u.Property(u => u.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                u.Property(u => u.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
                u.Property(u => u.PhoneNumber).HasColumnName("phone_number").HasMaxLength(10).IsRequired();

                
                // UNIQUE CONSTRAINT
                u.HasIndex(u => u.Email).IsUnique();

                // SEED DATA
                u.HasData(
                    new User()
                    {
                        Id = 22,
                        Name = "Aayush",
                        Email = "renuaayushmaddi@gmail.com",
                        PhoneNumber = "9876543219"
                    }
                );

            });

            modelBuilder.Entity<Notification>(n =>
            {
                n.HasKey(n => n.Id).HasName("PK_Notification_Id");;

                n.Property(n => n.Id).HasColumnName("id").ValueGeneratedOnAdd();

                n.Property(n => n.Message).HasColumnName("message").HasColumnType("text").IsRequired();

                n.Property(n => n.Type).HasColumnName("type").HasMaxLength(20).IsRequired();

                n.Property(n => n.SentAt).HasColumnName("sent_at").HasColumnType("timestamp without time zone");

                n.Property(n => n.UserId).HasColumnName("user_id");


                n.HasOne(n => n.User)
                 .WithMany(u => u.Notifications)
                 .HasForeignKey(n => n.UserId)
                 .HasConstraintName("FK_Notification_User")
                 .OnDelete(DeleteBehavior.Cascade);


                n.HasData(
                    new Notification()
                    {
                        Id = 17,
                        UserId = 22,
                        Message = "Welcome Notification",
                        Type = "EMAIL",
                        SentAt = DateTime.Now
                    }
                );
            });
        
        }
    }
}