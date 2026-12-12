namespace WebApplication1.Contracts
{
    public class UpdateProfileRequest
    {
        public string DisplayName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string City { get; set; }

        public string FavoriteGenre { get; set; }
    }
}
