using System.Runtime.CompilerServices;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Shows.Api.Shows;

public class MartenShowData(IDocumentSession session): ICreateShow
{
    public async Task<ShowDetailsModel> CreateShowAsync(ShowCreateModel request) 
    {
        var showToSave = request.MapToEntity(Guid.NewGuid());  //mapping request into the entity
        session.Store(showToSave);   //store action
        await session.SaveChangesAsync();
        var response = new ShowDetailsModel(showToSave.Id,showToSave.Name,showToSave.Description, showToSave.CreatedAt,showToSave.SteramingService);  // need to add params
        return response;
    }
}


public class ShowEntity 
{ 
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public string SteramingService { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public ShowDetailsModel MapToDetails() {
        return new ShowDetailsModel(Id, Name, Description, CreatedAt, SteramingService);
    }

}