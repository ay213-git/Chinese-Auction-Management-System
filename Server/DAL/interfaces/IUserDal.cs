
//using EF_core.Models;
//using EF_core.Models.DTO;

//public interface IUserDal
//{
//    Task<List<User>> GetAll();
//    Task<User?> GetById(int id);
//    Task<User?> GetByEmail(string email);
//    Task Add(User user);
//    Task<User?> Update( User user);
//    Task Delete(int id);
//}
using EF_core.Models;

public interface IUserDal
{
    Task<List<User>> GetAll();
    Task<User?> GetById(int id);
    Task<User?> GetByEmail(string email);
    Task Add(User user);
    Task<User?> Update(User user);
    Task Delete(int id);
}
