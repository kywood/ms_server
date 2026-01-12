namespace msServer.Service.Interfaces
{
    public interface IUserService
    {
        IEnumerable<string> GetAll();
        object GetById(int id);
        void Create(object body);
    }
}
