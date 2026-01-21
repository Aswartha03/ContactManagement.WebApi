
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.Infrastructure.Data;

public partial class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
    
    public virtual DbSet<Contact> Contacts { get; set; } 

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=L-DEV-0384;Database=AddressBookManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.ContactId).HasName("PK__Contacts__5C66259B9A901A31");

            entity.HasIndex(e => e.Email, "UQ__Contacts__A9D10534AC636240").IsUnique();

            entity.Property(e => e.Aadhaar).HasMaxLength(12);
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Company).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    } 

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
