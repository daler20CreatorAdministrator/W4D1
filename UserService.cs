public class UserService:IUserService
{
    List<User> users = new List<User>();

    public void Add(User user)
    {
        users.Add(user);
    }

    public void Delete(int id)
    {
        foreach (var item in users)
        {
            if (item.Id==id)
            {
                users.Remove(item);
                break;
            }
        }
    }

    public List<User> GetAll()
    {
        return users;
    }

    public void Update(User user)
    {
        foreach (var item in users)
        {
            if (item.Id == user.Id)
            {
                item.Name=user.Name;
                item.Adress=user.Adress;
            }
        }
    }
}