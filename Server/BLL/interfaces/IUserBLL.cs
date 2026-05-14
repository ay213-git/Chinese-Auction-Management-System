using EF_core.Models;
using EF_core.Models.DTO;

public interface IUserBLL
{
    Task<List<UserDTO>> GetAll();
    Task<UserDTO?> GetById(int id);
    Task Create(UserDTO user);
    Task Update(UserDTO user);
    Task Delete(int id);
    Task<User?> ValidateLogin(string email, string password);
}


