using System.Text;
using KKApp.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace KKApp.Identity.Server.Pages.Account;

/// <summary>
/// Target of the confirmation link: <c>/Account/ConfirmEmail?userId=...&amp;code=...</c>, where <c>code</c> is the
/// token from <see cref="UserManager{TUser}.GenerateEmailConfirmationTokenAsync"/>, Base64Url encoded.
/// </summary>
public class ConfirmEmailModel(UserManager<ApplicationUser> userManager) : PageModel
{
    public bool Confirmed { get; private set; }

    public async Task OnGetAsync(string? userId, string? code)
    {
        if (userId is null || code is null)
            return;

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return;

        try
        {
            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            Confirmed = (await userManager.ConfirmEmailAsync(user, token)).Succeeded;
        }
        catch (FormatException)
        {
            Confirmed = false;
        }
    }
}
