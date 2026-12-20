public interface IUserRepository
{
    User? FindByUsername(string username);
    int NextId();
    void Add(User user);
}