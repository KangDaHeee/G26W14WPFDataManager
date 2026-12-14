using Microsoft.EntityFrameworkCore;

namespace G26W14WPFDataManager;

public class GundamDb : DbContext {
    // 이렇게 써도 됨
    // public DbSet<Gundam> Gundams { get; set; }
    public DbSet<Gundam> Gundams => Set<Gundam>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        // gundams.db 파일로 저장
        optionsBuilder.UseSqlite("Data Source=gundams.db");
    }
}