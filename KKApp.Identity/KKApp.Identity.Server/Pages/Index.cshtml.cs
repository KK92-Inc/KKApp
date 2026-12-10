using KKApp.Identity.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KKApp.Identity.Server.Pages;

/// <summary>
/// The only "dashboard" the IdP has. Everything else about the account lives in the frontend and backend.
/// </summary>
[Authorize]
public class IndexModel(UserManager<ApplicationUser> userManager) : PageModel
{
    public string? Email { get; private set; }
    public bool TwoFactorEnabled { get; private set; }

    public async Task OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return;

        Email = user.Email;
        TwoFactorEnabled = await userManager.GetTwoFactorEnabledAsync(user);
    }
}
