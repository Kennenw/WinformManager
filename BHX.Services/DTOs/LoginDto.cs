namespace BHX.Services.DTOs
{
    public class LoginDTO
    {
        public LoginDTO() { }
        public LoginDTO(string username, string password) {
           UserName = username;
           Password = password;
        }
        public required string UserName { get; set; }
        public required string Password { get; set; }
    }
}
