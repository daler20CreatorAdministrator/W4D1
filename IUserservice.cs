public interface IUserService
{
    void Add(User user);
    List<User> GetAll();
    void Update(User user);
    void Delete (int id);
}