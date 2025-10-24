using Microsoft.EntityFrameworkCore;

// Đảm bảo tên class khớp với tên đã đăng ký trong Program.cs
public class VdkDbContext : DbContext
{
    public VdkDbContext(DbContextOptions<VdkDbContext> options) : base(options)
    {
    }

    // Tên DbSet phải khớp với tên Model (VdkCatalog)
    public DbSet<VdkCatalog> VdkCatalog { get; set; }

    
}