using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public class UserRepository
    {
        private readonly List<User> _users = new()
        {
            new User
            {
                Id = 1,
                Name = "John Doe",
                Email = "john@techhive.com",
                Department = "IT"
            }
        };

        public List<User> GetAll()
        {
            return _users;
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(x => x.Id == id);
        }

        public void Add(User user)
        {
            user.Id = _users.Max(x => x.Id) + 1;
            _users.Add(user);
        }

        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);

            if (user == null)
                return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Department = updatedUser.Department;

            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);

            if (user == null)
                return false;

            _users.Remove(user);

            return true;
        }
    }
}