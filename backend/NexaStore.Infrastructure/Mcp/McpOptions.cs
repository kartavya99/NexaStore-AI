using System.Security.Cryptography.X509Certificates;
using UglyToad.PdfPig.Outline;

namespace NexaStore.Infrastructure.Mcp
{
    public sealed class McpOptions
    {
        public const string SectionName = "Mcp";
        public bool Enabled { get; init; } = true;
        public bool UserForAssistant { get; init; } = true;
        public string ServerlUrl { get; init; } = "http://localhost:5175/mco";
        public int ConnectionTimeoutSeconds { get; init; } = 15;
        public string[] AllowedTools { get; init; } = { };

        public void Validation()
        {
            if (!Enabled) return;
            if(!Uri.TryCreate(ServerlUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            {
                throw new InvalidOperationException("MCP:ServerUrl must be an absolute HTTP or HTTPS URL.");
            }
            if(ConnectionTimeoutSeconds is < 1 or > 120)
            {
                throw new InvalidOperationException("MCP:ConnectionTimeourSeconds must be between 1 and 120");
            }
            if(AllowedTools.Length == 0 || AllowedTools.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidOperationException("MCP:AllowedTools must contain at leaset one valid tool name");
            }
            if(AllowedTools.Distinct(StringComparer.Ordinal).Count() != AllowedTools.Length)
            {
                throw new InvalidOperationException("MCP.AllowedTools cannot contain duplicate tool name");
            }
            
        }

    }
}
