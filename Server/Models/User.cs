

namespace EF_core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; }=string.Empty;
        public string PasswordHash { get; set; } = string.Empty;  // סיסמה (בפועל כדאי hash)
        public string Role { get; set; } =  "user"; // תפקיד המשתמש (user, manager וכו')
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>(); // קשר לרכישות
    }

}
