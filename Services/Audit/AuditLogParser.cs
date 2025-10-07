using EMS.Models.Admin;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EMS.Services.Audit
{
    public static class AuditActions
    {
        public const string Create = "Created";
        public const string Update = "Updated";
        public const string Delete = "Deleted";
        public const string Login = "LoggedIn";
        public const string Logout = "LoggedOut";
        public const string Export = "Exported";
        public const string Approve = "Approved";
        public const string Reject = "Rejected";
    }
    public class AuditLogViewModel
    {
        public AuditLog Log { get; set; }
        public List<AuditChangeEntry> Changes { get; set; }
    }
    public class AuditChangeEntry
    {
        public string PropertyName { get; set; }
        public string Original { get; set; }
        public string Current { get; set; }
    }

    public static class AuditLogParser
    {
        public static List<AuditChangeEntry> ParseChanges(string json)
        {
            var changes = new List<AuditChangeEntry>();

            if (string.IsNullOrWhiteSpace(json)) return changes;

            try
            {
                // Safe check: JSON must start with '{'
                if (!json.TrimStart().StartsWith("{"))
                {
                    changes.Add(new AuditChangeEntry
                    {
                        PropertyName = "Message",
                        Original = null,
                        Current = json
                    });

                    return changes;
                }

                var node = JsonNode.Parse(json);
                if (node is not JsonObject obj) return changes;

                foreach (var prop in obj)
                {
                    var original = prop.Value?["Original"]?.ToString();
                    var current = prop.Value?["Current"]?.ToString();

                    changes.Add(new AuditChangeEntry
                    {
                        PropertyName = prop.Key,
                        Original = original,
                        Current = current
                    });
                }
            }
            catch
            {
                // Fallback to storing raw value as message
                changes.Add(new AuditChangeEntry
                {
                    PropertyName = "Message",
                    Original = null,
                    Current = json
                });
            }

            return changes;
        }
    }
}
