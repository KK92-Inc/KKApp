using System.ComponentModel.DataAnnotations;
using KKApp.Identity.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace KKApp.Identity.Server.Pages.Account.Manage;

[Authorize]
public class PasswordModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IOpenIddictAuthorizationManager authorizationManager,
    IOpenIddictTokenManager tokenManager
) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool Changed { get; private set; }

    public sealed class InputModel
    {
        [Required, DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        // Length and complexity are enforced by the Identity password options, not duplicated here.
        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var result = await userManager.ChangePasswordAsync(user, Input.CurrentPassword, Input.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        // Changing the password rotates the security stamp: keep this browser signed in.
        await signInManager.RefreshSignInAsync(user);

        // Whoever else holds a refresh token for this account must not keep it. Third-party consent
        // (permanent authorizations) is kept: those apps only need a new code flow, not a new consent.
        var subject = await userManager.GetUserIdAsync(user);
        await foreach (var authorization in authorizationManager.FindAsync(
            subject: subject, client: null, status: Statuses.Valid, type: AuthorizationTypes.AdHoc, scopes: null))
        {
            await authorizationManager.TryRevokeAsync(authorization);
        }
        await tokenManager.RevokeBySubjectAsync(subject);

        Input = new();
        Changed = true;
        ModelState.Clear();
        return Page();
    }
}
