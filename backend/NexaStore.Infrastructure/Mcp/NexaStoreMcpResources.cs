using ModelContextProtocol.Server;
using System.Text.Json;

namespace NexaStore.Infrastructure.Mcp
{
    [McpServerResourceType]
    public sealed class NexaStoreMcpResources
    {
        [McpServerResource(
            UriTemplate = "nexastore://capabilities",
            Name = "nexastroe-capabilities",
            Title = "NexaStore MCP Capabilities",
            MimeType = "applicatioin/JSON")]

        public string GetCapabilities() => JsonSerializer.Serialize(new
        {
            service = "NexaStore",
            version = "1.0",
            transport = "Streamable HTTP",
            access = "read-only",
            domains = new[] { "catalogue", "product-details", "inventory", "categories", "knowledge-base"},
            grounding = new
            {
                retriveal = "hybrid",
                citation = true,
                insufficientEvidenceRefual = true,
            },
            boundries = new[] {"no carts", " no orders", "no customer data", "no write operations"}
        });
    }
}
