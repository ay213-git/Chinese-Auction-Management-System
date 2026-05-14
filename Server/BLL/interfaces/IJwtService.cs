
using EF_core.Models;

namespace EF_core.BLL.interfaces
{
    public interface IJwtService
    {
        public string GenerateToken(User user);
    }
}