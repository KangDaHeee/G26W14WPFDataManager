namespace G26W14WPFDataManager;

public static class SampleGundams {
    public static Gundam[] All() => [
        new(0, "건담", "RX-78-2", "연방군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt1_ov.png"),
        new(0, "자쿠 II", "MS-06", "지온군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt2_ov.png"),
        new(0, "건탱크", "RX-75-4", "연방군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt3_ov.png"),
        new(0, "건캐논", "RX-77-2", "연방군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt4_ov.png"),
        new(0, "캠퍼", "MS-18E", "지온군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt5_ov.png"),
        new(0, "즈고크", "MSM-07", "지온군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt6_ov.png"),
        new(0, "뉴건담", "RX-93", "연방군",
            "http://sanriokorea.co.kr/wp-content/themes/sanrio/images/new_main_crt7_ov.png")
    ];
}

public class EfGundamRepository : IGundamRepository {
    public EfGundamRepository() {
        using GundamDb db = new();
        if (db.Database.EnsureCreated()) {
            db.Gundams.AddRange(SampleGundams.All());
            db.SaveChanges();
        }
    }

    public List<Gundam> GetAll() {
        using GundamDb db = new();
        return db.Gundams.OrderBy(g => g.Id).ToList();
    }

    public void Add(Gundam gundam) {
        using GundamDb db = new();
        db.Gundams.Add(gundam);
        db.SaveChanges();
    }

    public void Remove(int id) {
        using GundamDb db = new();
        Gundam? found = db.Gundams.Find(id);
        if (found is null) return;
        db.Gundams.Remove(found);
        db.SaveChanges();
    }
}
