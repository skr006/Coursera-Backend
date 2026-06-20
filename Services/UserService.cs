using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;

        public UserService(UserRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<User> GetUsers()
        {
            return _repository.GetAll();
        }

        public User? GetUser(int id)
        {
            return _repository.GetById(id);
        }

        public void AddUser(User user)
        {
            _repository.Add(user);
        }

        public bool UpdateUser(int id, User user)
        {
            return _repository.Update(id, user);
        }

        public bool DeleteUser(int id)
        {
            return _repository.Delete(id);
        }
    }
}