using msServer.Service.Interfaces;

namespace msServer.Service
{
    public class UserService : IUserService
    {
        public IEnumerable<string> GetAll()
            => new[] { "user1", "user2" };

        public object GetById(int id)
            => new { id, name = "user" + id };

        public void Create(object body)
        {
            // TODO: 저장 로직
        }
    }
}
