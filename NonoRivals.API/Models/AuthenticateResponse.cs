namespace NonoRivals.API.Models
{
    public class AuthenticateResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string PlayerId { get; set; }
        public string Token { get; set; }


        public AuthenticateResponse(NonoRivals.BL.Models.Players.Player user, string token)
        {
            Id = user.Id;
            UserName = user.Username;
            PlayerId = user.Id.ToString();
            Token = token;
        }
    }
}