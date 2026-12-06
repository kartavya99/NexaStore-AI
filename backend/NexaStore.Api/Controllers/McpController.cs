using Microsoft.AspNetCore.Mvc;
using NexaStore.Infrastructure.Mcp;

namespace NexaStore.Api.Controllers
{
    [ApiController]
    [Route("api/mcp")]
    [Tags("Model Context Protocol")]
    public class McpController(McpOptions options): ControllerBase
    {
        [HttpGet("status")]
        public ActionResult<object> GetStatus() => Ok(
            new
            {
                options.Enabled,
                options.UserForAssistant,
                EndPoint = "/mcp",
                Transport = "streamable HTTP",
                Protocol = "MCP",
                Tools = options.AllowedTools
            });
    }
}
