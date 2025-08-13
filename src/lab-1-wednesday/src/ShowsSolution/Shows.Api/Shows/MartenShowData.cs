using Marten;
namespace Shows.Api.Shows;

public class MartenShowData(IDocumentSession session): ICreateShow
{
    public async Task<ShowDetailsModel> CreateShowAsync(ShowCreateModel request) 
    {
        var showToSave = request.MapToEntity(Guid.NewGuid());  // slime?
        session.Store(showToSave);
        await session.SaveChangesAsync();
        var response = new ShowDetailsModel(showToSave.Id,showToSave.Name,showToSave.Description,showToSave.SteramingService);  // need to add params
        return response;
    }
}


public class ShowEntity 
{ 
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string SteramingService { get; set; }

    public ShowDetailsModel MapToDetails() {
        return new ShowDetailsModel(Id, Name, Description, SteramingService);
    }

}