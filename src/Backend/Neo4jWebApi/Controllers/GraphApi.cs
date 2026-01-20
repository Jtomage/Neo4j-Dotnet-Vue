using ApplicationLayer;
using Infrastructure.GraphDBObjects;
using Microsoft.AspNetCore.Mvc;

namespace Neo4jWebApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class GraphApi : ControllerBase
  {
    [HttpPost("add")]
    public async Task<ActionResult<GraphData>> Add
    (
      [FromBody] GraphData graphData,
      [FromServices] ApplicationInvoker<Node> nodeInovker,
      [FromServices] ApplicationInvoker<Relationship> relInovker,
      CancellationToken cancellation = default
    )
    {
      try
      {
        return Ok();
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }


  }
}
