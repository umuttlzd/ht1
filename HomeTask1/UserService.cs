namespace HomeTask1;

public class UserService
{
    public User[] users = new User[10];
    public void Create(User user)
    {
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i] == null)
            {
                users[i] = user;
                break;
            }
        }
        Console.WriteLine(user);
    }

    public User GetById(int id)
    {
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i] != null && users[i].GetId() == id)
            {
                return users[i];
            }
        }
        return null;
    }


    public void GetAll()
    {
        for (int i = 0; i < users.Length; i++)
        {
            Console.WriteLine(users[i]);

        }
    }

    public void Delete(int id)
    {
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i] != null && users[i].GetId() == id)
            {
                users[i] = null;
                return;
            }
        }
        Console.WriteLine("Istifadeci tapilmadi.");
    }
}
