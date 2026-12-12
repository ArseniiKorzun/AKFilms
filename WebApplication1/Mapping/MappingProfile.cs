using AutoMapper;
using WebApplication1.Contracts;
using Cinema.Business.Dtos;
using Cinema.Domain.Entities;

namespace WebApplication1.Mapping
{
    public class MappingProfile : Profile
    {
        private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static SubscriptionTier ParseTier(string value) =>
            string.IsNullOrWhiteSpace(value) ? SubscriptionTier.Free : Enum.Parse<SubscriptionTier>(value, true);

        public MappingProfile()
        {
            CreateMap<Movie, MovieResponse>()
                .ForMember(d => d.RequiredTier, o => o.MapFrom(s => s.RequiredTier.ToString()));

            CreateMap<TmdbSearchResultDto, TmdbSearchResultResponse>();

            CreateMap<CreateMovieRequest, Movie>()
                .ForMember(d => d.IsPublished, o => o.MapFrom(_ => false))
                .ForMember(d => d.RequiredTier, o => o.MapFrom(s => ParseTier(s.RequiredTier)))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Sessions, o => o.Ignore());

            CreateMap<UpdateMovieRequest, Movie>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.RequiredTier, o =>
                {
                    o.Condition(s => !string.IsNullOrEmpty(s.RequiredTier));
                    o.MapFrom(s => ParseTier(s.RequiredTier));
                })
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Sessions, o => o.Ignore());

            CreateMap<TariffPlan, TariffPlanResponse>()
                .ForMember(d => d.Tier, o => o.MapFrom(s => s.Tier.ToString()));

            CreateMap<SubscriptionStatusDto, SubscriptionStatusResponse>()
                .ForMember(d => d.Tier, o => o.MapFrom(s => s.Tier.ToString()));

            CreateMap<MovieSearchRequest, MovieSearchDto>();

            CreateMap<MovieComment, MovieCommentResponse>();

            CreateMap<CreateMovieCommentRequest, MovieComment>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.MovieId, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

            CreateMap<UpdateMovieCommentRequest, MovieComment>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.MovieId, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<MovieSession, MovieSessionResponse>()
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie.Title))
                .ForMember(d => d.StartsAt, o => o.MapFrom(s => DateTime.SpecifyKind(s.StartsAt, DateTimeKind.Utc)));

            CreateMap<CreateMovieSessionRequest, MovieSession>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore());

            CreateMap<UpdateMovieSessionRequest, MovieSession>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore());

            CreateMap<IdentityLoginRequest, LoginDto>().ReverseMap();

            CreateMap<User, UserProfileResponse>()
                .ForMember(d => d.Roles, o => o.Ignore());

            CreateMap<UpdateProfileRequest, User>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.DisplayName.Trim()))
                .ForMember(d => d.FirstName, o => o.MapFrom(s => Clean(s.FirstName)))
                .ForMember(d => d.LastName, o => o.MapFrom(s => Clean(s.LastName)))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => Clean(s.PhoneNumber)))
                .ForMember(d => d.City, o => o.MapFrom(s => Clean(s.City)))
                .ForMember(d => d.FavoriteGenre, o => o.MapFrom(s => Clean(s.FavoriteGenre)));

            CreateMap<MovieSuggestion, MovieSuggestionResponse>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.UserDisplayName, o => o.MapFrom(s => s.User.DisplayName));

            CreateMap<IdentityRegisterRequest, User>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.Login))
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.DisplayName.Trim()))
                .ForMember(d => d.City, o => o.MapFrom(s => s.City == null ? null : s.City.Trim()))
                .ForMember(d => d.FavoriteGenre, o => o.MapFrom(s => s.FavoriteGenre == null ? null : s.FavoriteGenre.Trim()))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
        }
    }
}
