namespace G26W14WPFDataManager;

public interface IGundamRepository {
    List<Gundam> GetAll();
    void Add(Gundam gundam);
    void Remove(int id);
}
