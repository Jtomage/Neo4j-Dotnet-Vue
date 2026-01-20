using ApplicationLayer;
using ApplicationLayer.Commands;
using Infrastructure.GraphDBObjects;
using Microsoft.AspNetCore.Mvc;

namespace Neo4jWebApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class NodeApi : ControllerBase
  {

    [HttpGet]
    public ActionResult<string> Test()
    {

      return "This is a test";
    }

    /// <summary>
    /// Add Node to database
    /// </summary>
    /// <param name="node"></param>
    /// <param name="cancellationToken"></param>
    /// <param name="insertNodeCommand"></param>
    /// <returns></returns>
    [HttpPost("add")]
    public async Task<ActionResult<Node>> Add
    (
      [FromBody] Node node,
      [FromServices] ApplicationInvoker<Node> nodeInovker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        // create the command
        var insertCommand = new InsertCommand<Node>()
        {
          Entity = node,
        };

        // invoke the command
        var result = await nodeInovker.ExecuteAsync(insertCommand, cancellationToken);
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
      [FromBody] Node deleteNode,
      [FromServices] ApplicationInvoker<Node> nodeInovker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        // create the command
        var deleteCommand = new DeleteCommand<Node>()
        {
          Entity = deleteNode
        };

        var result = await nodeInovker.ExecuteAsync(deleteCommand, cancellationToken);
        if (result)
          return Ok();
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }

      return BadRequest();
    }

    [HttpPut()]
    public async Task<ActionResult> Update
    (
      [FromBody] Node newNode,
      [FromBody] Node oldNode,
      [FromServices] ApplicationInvoker<Node> nodeInovker,
      CancellationToken cancellationToken = default
    )
    {
      try
      {
        var updateCommand = new UpdateCommand<Node>()
        {
          Entity = newNode,
          OldEntity = oldNode
        };

        var result = await nodeInovker.ExecuteAsync(updateCommand, cancellationToken);
        return Ok(result);
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

  }
}
