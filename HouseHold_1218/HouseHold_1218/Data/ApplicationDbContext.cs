using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HouseHold_1218.Models;

namespace HouseHold_1218.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<IncomeCategory> IncomeCategory { get; set; } = default!;
        public DbSet<IncomeType> IncomeType { get; set; } = default!;
        public DbSet<Payment> Payment { get; set; } = default!;
        public DbSet<PaymentMethod> PaymentMethod { get; set; } = default!;
        public DbSet<PaymentType> PaymentType { get; set; } = default!;
        public DbSet<SubjectName> SubjectName { get; set; } = default!;
    }
}
