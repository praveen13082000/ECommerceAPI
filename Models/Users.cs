namespace EcommerceApi.Models
{
    public class Users
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string PassWordHash { get; set; }

        public string Role { get; set; }

        public string RefreshToken { get; set; }

        public DateTime RefreshTokenExpiry { get; set; }
    }
}
