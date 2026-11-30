using Microsoft.AspNetCore.Mvc;
using NexaStore.Application.Knowledge;

namespace NexaStore.Api.Controllers
{
    [ApiController]
    [Route("api/knowledge")]
    [Tags("Knowledge Base")]
    public class KnowledgeController(IKnowledgeService knowlege) : ControllerBase
    {
        [HttpGet("status")]
        public async Task<ActionResult<KnowledgeStatusDto>> GetStatus(CancellationToken cancellationToken) =>
            Ok(await knowlege.GetStatusAsync(cancellationToken));

        [HttpPost("ingest")]
        public async Task<ActionResult<KnowledgeIngestionResult>> Ingest(CancellationToken cancellationToken) =>
            Ok(await knowlege.IngestAsync(cancellationToken));

        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyCollection<KnowledgeSearchResult>>> Search(
            [FromQuery] string query,
            [FromQuery] int limit = 5,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ModelState.AddModelError(nameof(query), "A serach query is required");
                return ValidationProblem(ModelState);
            }
            return Ok(await knowlege.SearchAsync(query, limit, cancellationToken));
        }
    }
}
