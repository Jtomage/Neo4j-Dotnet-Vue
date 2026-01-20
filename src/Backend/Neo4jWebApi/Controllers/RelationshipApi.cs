using ApplicationLayer;
using ApplicationLayer.Commands;
using Infrastructure.GraphDBObjects;
using Microsoft.AspNetCore.Mvc;

namespace Neo4jWebApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class RelationshipApi : ControllerBase
  {

    [HttpPost("add")]
    public async Task<ActionResult<Relationship>> Add
    (
      [FromBody] Relationship relationship,
      [FromServices] ApplicationInvoker<Relationship> relInvoker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        // create command
        var insertCommand = new InsertCommand<Relationship>()
        {
          Entity = relationship
        };

        // invoke command
        var result = await relInvoker.ExecuteAsync(insertCommand, cancellationToken);
        return Ok(result);
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    [HttpDelete("delete")]
    public async Task<ActionResult> Delete
    (
      [FromBody] Relationship relationship,
      [FromServices] ApplicationInvoker<Relationship> relInvoker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        var deleteCommand = new DeleteCommand<Relationship>()
        {
          Entity = relationship
        };

        var result = await relInvoker.ExecuteAsync(deleteCommand, cancellationToken);
        return Ok(result);
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    [HttpPut("update")]
    public async Task<ActionResult> Update
    (
      [FromBody] Relationship newRelationship,
      [FromBody] Relationship oldRelationship,
      [FromServices] ApplicationInvoker<Relationship> relInvoker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        var updateCommand = new UpdateCommand<Relationship>()
        {
          Entity = newRelationship,
          OldEntity = oldRelationship,
        };

        var result = await relInvoker.ExecuteAsync(updateCommand, cancellationToken);
        return Ok(result);
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

  }
}
