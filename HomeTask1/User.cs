namespace HomeTask1;

public class User
{
    public int id;
    public string name;
    public string email;

    public User(int Id, string Name, string Email)
    {
        id = Id;
        name = Name;
        email = Email;
    }


    public override string ToString()
    {
        return $"Id:{id} Name:{name} Email:{email}";
    }

    public int GetId()
    {
        return id;
    }


}
