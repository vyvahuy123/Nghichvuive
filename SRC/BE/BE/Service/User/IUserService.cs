using BE.Models;

namespace BE.Service.Users
{
    public interface IUserService
    {
        List<User> GetAllUser();
        bool AddUser(User user);
        bool UpdateUser(User user);
        bool RemoveUser(User user);
    }
}
