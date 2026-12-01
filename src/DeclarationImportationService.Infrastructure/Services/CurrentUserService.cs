using System.Security.Claims;
using DeclarationImportationService.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DeclarationImportationService.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserName
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return "System";
            }

            var headerName = httpContext.Request.Headers["X-User-Name"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerName))
            {
                return headerName.Trim();
            }

            var user = httpContext.User;
            if (user.Identity?.IsAuthenticated == true)
            {
                var displayName = user.FindFirstValue("displayName");
                if (!string.IsNullOrWhiteSpace(displayName))
                {
                    return displayName.Trim();
                }

                var claimName =
                    user.FindFirstValue(ClaimTypes.Name) ??
                    user.FindFirstValue("name") ??
                    user.Identity.Name;

                if (!string.IsNullOrWhiteSpace(claimName))
                {
                    return claimName.Trim();
                }
            }

            var headerCode = httpContext.Request.Headers["X-User-Code"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerCode))
            {
                return headerCode.Trim();
            }

            return "System";
        }
    }

    public string OrganisationCode
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return string.Empty;
            }

            var headerCode = httpContext.Request.Headers["X-Organisation-Code"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerCode))
            {
                return headerCode.Trim();
            }

            return httpContext.User.FindFirstValue("organisationCode")?.Trim() ?? string.Empty;
        }
    }

    public string OrganisationType
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return string.Empty;
            }

            var headerType = httpContext.Request.Headers["X-Organisation-Type"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerType))
            {
                return headerType.Trim();
            }

            return httpContext.User.FindFirstValue("organisationType")?.Trim() ?? string.Empty;
        }
    }

    public IReadOnlyCollection<string> Roles
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return Array.Empty<string>();
            }

            var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var headerRoles = httpContext.Request.Headers["X-User-Roles"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerRoles))
            {
                foreach (var role in headerRoles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    roles.Add(role);
                }
            }

            foreach (var claim in httpContext.User.Claims.Where(claim =>
                         claim.Type == ClaimTypes.Role || claim.Type is "role" or "roles"))
            {
                if (!string.IsNullOrWhiteSpace(claim.Value))
                {
                    roles.Add(claim.Value.Trim());
                }
            }

            return roles.ToArray();
        }
    }
}
