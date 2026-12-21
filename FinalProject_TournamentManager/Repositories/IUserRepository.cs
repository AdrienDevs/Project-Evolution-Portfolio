public interface IUserRepository
{
    User? FindByUsername(string username);
    void Add(User user);
}