using Mdms.Web.Models.Portal;

namespace Mdms.Web.Services.Pages;

public static partial class PortalPageCatalog
{
    private delegate void Register(string role, string slug, string title, string subtitle, string endpoint, string kind = "table", string? chart = null, string? action = null, PageStat[]? stats = null, PageColumn[]? columns = null, string[]? filters = null, string[]? tabs = null, (string Label, string Url)[]? quickLinks = null);
    private static PageColumn[] Columns(params (string Label, string Key)[] columns) => columns.Select(x => new PageColumn(x.Label, x.Key)).ToArray();
    private static PageStat[] Stats(params (string Label, string Hint, string Icon)[] stats) => stats.Select(x => new PageStat(x.Label, "—", x.Hint, x.Icon)).ToArray();

    private static readonly IReadOnlyDictionary<string, PortalPageDefinition> Pages = BuildPages();

    public static PortalPageDefinition? Find(string role, string slug, bool hasId)
    {
        if (slug == "profile" && role != "user") return new PortalPageDefinition { Role = role, RoleLabel = role == "zone" ? "Zone admin" : "Enterprise", Slug = "profile", Title = "Profile & Settings", Subtitle = "Manage your personal preferences.", Endpoint = "", Kind = "settings", Tabs = ["Profile", "Security", "Notifications"] };
        var key = hasId ? $"{role}/{slug}-details" : $"{role}/{slug}";
        return Pages.GetValueOrDefault(key);
    }

    private static IReadOnlyDictionary<string, PortalPageDefinition> BuildPages()
    {
        var pages = new Dictionary<string, PortalPageDefinition>();
        void Add(string role, string slug, string title, string subtitle, string endpoint, string kind = "table",
            string? chart = null, string? action = null, PageStat[]? stats = null, PageColumn[]? columns = null,
            string[]? filters = null, string[]? tabs = null, (string Label, string Url)[]? quickLinks = null)
        {
            var roleLabel = role switch { "user" => "End-user", "zone" => "Zone admin", _ => "Enterprise" };
            pages[$"{role}/{slug}"] = new PortalPageDefinition
            {
                Role = role, RoleLabel = roleLabel, Slug = slug, Title = title, Subtitle = subtitle,
                Endpoint = endpoint, Kind = kind, ChartTitle = chart, ActionLabel = action,
                Stats = stats ?? [], Columns = columns ?? [], Filters = filters ?? [], Tabs = tabs ?? [], QuickLinks = quickLinks ?? []
            };
        }

        RegisterEndUser(Add);
        RegisterZone(Add);
        RegisterEnterprise(Add);
        return pages;
    }
}
