namespace WebApplication1.Contracts
{
    public class UserProfileResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string FavoriteGenre { get; set; }
        public List<string> Roles { get; set; } = [];
    }
}
