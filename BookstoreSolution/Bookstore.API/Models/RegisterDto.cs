namespace Bookstore.API.Models
{
    public class RegisterDto
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = ""; // plain password from client
    }
}
