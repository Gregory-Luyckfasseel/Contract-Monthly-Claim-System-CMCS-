using Microsoft.EntityFrameworkCore;

namespace CMCS.Models
{
    public class CMCSdbContext : DbContext
    {
        public CMCSdbContext(DbContextOptions<CMCSdbContext> options)
            : base(options)
        {
        }

        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<Coordinator> Coordinators { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
        public DbSet<HR> HR { get; set; }

    }
}
