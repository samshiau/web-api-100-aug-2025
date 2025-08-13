using Marten;
using Microsoft.AspNetCore.Mvc;

namespace Shows.Api.Shows;

public class ShowsController: ControllerBase
{
    [HttpPost("shows")]
    public async Task<ActionResult> AddAShowAsync(
        [FromBody] ShowCreateModel request,
        [FromServices] ICreateShow showCreator) 
    {
        ShowDetailsModel response = await showCreator.CreateShowAsync(request);
        return Created($"/shows/{response.Id}", response);
    }

}




public record ShowCreateModel { 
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
            SteramingService = StreamingService,
        };    
    }
}


public record ShowDetailsModel(Guid Id, string Name, string Description, string StreamingService); //need params