using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Mdms.Web.Services.ApiClient;
using Mdms.Web.Services.Navigation;
using Mdms.Web.Services.Pages;
using Mdms.Web.ViewModels.Portal;

namespace Mdms.Web.Controllers;

public sealed class PortalController(MdmsApiClient api) : Controller
{
    [HttpGet("/{role}/{**page}")]
    public async Task<IActionResult> Index(string role, string? page, CancellationToken cancellationToken)
    {
        role = role.ToLowerInvariant();
        if (!PortalNavigation.IsValidRole(role)) return NotFound();

        var parts = (page ?? "dashboard").Split('/', StringSplitOptions.RemoveEmptyEntries);
        var slug = parts.FirstOrDefault() ?? "dashboard";
        if (parts.Length > 2) return NotFound();
        var hasId = parts.Length > 1;
        var definition = PortalPageCatalog.Find(role, slug, hasId);
        if (definition is null) return NotFound();

        var endpoint = definition.Endpoint;
        if (hasId && slug is "bills" or "meters" or "zones" or "users")
            endpoint = $"api/{(slug == "users" ? "customers" : slug)}/{Uri.EscapeDataString(parts[1])}";

        var model = new PortalViewModel
        {
            Page = definition,
            CurrentPath = "/" + role + "/" + (page ?? "dashboard"),
            Navigation = PortalNavigation.For(role)
        };

        if (!string.IsNullOrWhiteSpace(endpoint))
        {
            try
            {
                model.ApiData = await api.GetAsync(endpoint, cancellationToken);
                model.Rows = ReadRows(model.ApiData);
            }
            catch (HttpRequestException)
            {
                model.ApiError = "The shared MDMS API could not be reached. Start the backend and retry.";
            }
            catch (JsonException)
            {
                model.ApiError = "The API returned an invalid JSON response.";
            }
            catch (TaskCanceledException)
            {
                model.ApiError = "The shared MDMS API did not respond in time. Try again.";
            }
        }

        return View($"~/Views/{(role == "user" ? "EndUser" : role == "zone" ? "Zone" : "Enterprise")}/Index.cshtml", model);
    }

    [HttpGet("/profile")]
    public IActionResult Profile(string role = "enterprise")
    {
        role = role.ToLowerInvariant();
        if (!PortalNavigation.IsValidRole(role)) role = "enterprise";
        var definition = PortalPageCatalog.Find(role, "profile", false)!;
        return View($"~/Views/{(role == "user" ? "EndUser" : role == "zone" ? "Zone" : "Enterprise")}/Index.cshtml", new PortalViewModel
        {
            Page = definition,
            CurrentPath = "/profile",
            Navigation = PortalNavigation.For(role)
        });
    }

    [HttpGet("/maintenance")]
    public IActionResult Maintenance() => View("~/Views/States/Maintenance.cshtml");

    [HttpGet("/access-denied")]
    public IActionResult AccessDenied() => View("~/Views/States/AccessDenied.cshtml");

    [HttpGet("/error")]
    public IActionResult Error() => View("~/Views/States/Error.cshtml");

    private static IReadOnlyList<IReadOnlyDictionary<string, string?>> ReadRows(JsonElement? payload)
    {
        if (payload is not { ValueKind: JsonValueKind.Array } value &&
            payload is not { ValueKind: JsonValueKind.Object }) return [];

        var array = payload.Value;
        if (array.ValueKind == JsonValueKind.Object && array.TryGetProperty("data", out var data)) array = data;
        if (array.ValueKind != JsonValueKind.Array) return [];

        return array.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.Object)
            .Select(item => (IReadOnlyDictionary<string, string?>)item.EnumerateObject()
                .ToDictionary(property => property.Name, property => property.Value.ValueKind == JsonValueKind.Null ? null : property.Value.ToString(), StringComparer.OrdinalIgnoreCase))
            .ToArray();
    }
}
