using Marten;
using Microsoft.AspNetCore.Mvc;

namespace Shows.Api.Shows;

public class ShowsController: ControllerBase
{
    [HttpPost("/shows")]
    public async Task<ActionResult> AddAShowAsync(
        [FromBody] ShowCreateModel request,
        [FromServices] ICreateShow showCreator) 
    {
        ShowDetailsModel response = await showCreator.CreateShowAsync(request); // calling data file
        return Created($"/shows/{response.Id}", response);
    }

}




public record ShowCreateModel {    // being used in the beginnging of my api call
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string StreamingService { get; set; }

    public ShowEntity MapToEntity(Guid id) 
    {
        return new ShowEntity
        {
            Id = id,
            Name = Name,
            Description = Description,
            CreatedAt = DateTimeOffset.UtcNow,
            SteramingService = StreamingService,
        };    
    }
}


public record ShowDetailsModel(Guid Id, string Name, string Description, DateTimeOffset createdAt, string StreamingService); //need params