public class UserService
{
    public string GetUserName(User user)
    {
        return user.Name.ToUpper() + user.Address.City;
    }
}
