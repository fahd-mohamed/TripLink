using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using TripLink.Domain.Entities;

namespace TripLink.Persistence.Data
{
    public class TripLinkDbContext : DbContext
    {
        public TripLinkDbContext(DbContextOptions<TripLinkDbContext> options) : base(options)
        {

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Trip> Trips { get; set; }

        public DbSet<Shipment> Shipments { get; set; }

        public DbSet<ShipmentOffer> ShipmentOffers { get; set; }

        public DbSet<ShipmentStatusHistory> ShipmentStatusHistories { get; set; }

        public DbSet<PackageCategory> PackageCategories { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<Conversation> Conversations { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Report> Reports { get; set; }

        public DbSet<Wallet> Wallets { get; set; }

        public DbSet<WalletTransaction> WalletTransactions { get; set; }


      
    }
}
