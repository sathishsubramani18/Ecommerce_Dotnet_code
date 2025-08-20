using Ecommerce.Model;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DB
{
    public class ApplicatoinDBcontext : DbContext
    {

        public ApplicatoinDBcontext(DbContextOptions<ApplicatoinDBcontext> options) : base(options)
        {


        }

        public DbSet<Register> Users { get; set; }
        public DbSet<Members> RegisteredMembers { get; set; }

    }
}
