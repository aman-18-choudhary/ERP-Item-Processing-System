using System.Data.Entity;

namespace ItemProcessingSystem.Models
{
    /// <summary>
    /// The bridge between your C# code and SQL Server.
    /// Entity Framework uses this class to:
    ///   1. Know which tables exist (DbSet properties)
    ///   2. Configure relationships (OnModelCreating)
    ///   3. Track changes and generate SQL queries
    /// 
    /// WHY "DefaultConnection"?
    /// This matches the connection string name in Web.config.
    /// EF looks up this name to find the database server and database name.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection")
        {
        }

        /// <summary>
        /// DbSet = a table in the database.
        /// Each DbSet<T> maps entity class T to a SQL table.
        /// </summary>
        public DbSet<User> Users { get; set; }
        public DbSet<Item> Items { get; set; }

        /// <summary>
        /// Fluent API configuration — runs when EF creates/validates the model.
        /// 
        /// WHY use Fluent API instead of just Data Annotations?
        /// Some relationships (like self-referencing) are too complex for 
        /// annotations alone. Fluent API gives you full control.
        /// </summary>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ─── Self-Referencing Relationship Configuration ─────────
            // 
            // This tells EF:
            //   - An Item Has OPTIONAL Parent (HasOptional) → because root items have no parent
            //   - A Parent has MANY Children (WithMany)
            //   - The FK column is ParentId (HasForeignKey)
            //   - Do NOT cascade delete (WillCascadeOnDelete(false))
            //
            // WHY no cascade delete?
            // With cascade delete on a self-referencing table, deleting a parent
            // would recursively delete ALL descendants. This could accidentally
            // wipe out entire item trees. We handle deletion manually in our 
            // Service Layer instead, giving us full control.

            modelBuilder.Entity<Item>()
                .HasOptional(i => i.Parent)
                .WithMany(i => i.Children)
                .HasForeignKey(i => i.ParentId)
                .WillCascadeOnDelete(false);

            // ─── User Email Uniqueness ───────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
