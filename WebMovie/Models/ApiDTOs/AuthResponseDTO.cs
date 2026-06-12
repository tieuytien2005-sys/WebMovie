namespace WebMovie.Models.ApiDTOs
{
    public class AuthResponseDTO
    {
        public string Token { get; set; } = null!;
        public string Expiration { get; set; } = null!;
    }
}
