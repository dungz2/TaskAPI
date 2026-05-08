using Microsoft.EntityFrameworkCore;
using MyTaskFlowAPI.Models;

namespace MyTaskFlowAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WorkSpace> WorkSpaces { get; set; }
        public DbSet<WorkspaceMember> WorkspaceMembers { get; set; }
        public DbSet<Task_Item> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // composite primary key for workspace member
            modelBuilder.Entity<WorkspaceMember>()
                .HasKey(wm => new { wm.WORKSPACEID, wm.USERID });

            // relationships
            modelBuilder.Entity<WorkSpace>()
                .HasMany(w => w.Members)
                .WithOne(m => m.WorkSpace)
                .HasForeignKey(m => m.WORKSPACEID);

            modelBuilder.Entity<User>()
                .HasMany(u => u.WorkSpaceMemberships)
                .WithOne(m => m.User)
                .HasForeignKey(m => m.USERID);

            modelBuilder.Entity<WorkSpace>()
                .HasOne(w => w.Owner)
                .WithMany(u => u.OwnedWorkSpaces)
                .HasForeignKey(w => w.OWNER_ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Task_Item>()
                .HasOne(t => t.WorkSpace)
                .WithMany(w => w.Tasks)
                .HasForeignKey(t => t.WorkSpaceId);

            modelBuilder.Entity<Task_Item>()
                .HasOne(t => t.AssignedUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.ASSIGNED_USERID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}