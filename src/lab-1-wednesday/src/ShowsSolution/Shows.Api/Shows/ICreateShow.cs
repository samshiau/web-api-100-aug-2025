namespace Shows.Api.Shows;

public interface ICreateShow
{
    Task<ShowDetailsModel> CreateShowAsync(ShowCreateModel request);
}
