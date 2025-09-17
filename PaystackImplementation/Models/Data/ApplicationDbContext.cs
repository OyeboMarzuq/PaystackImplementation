using Microsoft.EntityFrameworkCore;
using PaystackImplementation.Models.Entities;
using System.Collections.Generic;

namespace PaystackImplementation.Models.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<PaymentRequest> PaymentRequests { get; set; }
    }
}
