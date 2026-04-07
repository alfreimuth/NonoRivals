namespace NonoRivals.UI.Services
{
    public class AuthenticateRequestDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class AuthenticateResponseDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Token { get; set; } = "";
    }

    public class ApiMessageDto
    {
        public string Message { get; set; } = "";
    }
}