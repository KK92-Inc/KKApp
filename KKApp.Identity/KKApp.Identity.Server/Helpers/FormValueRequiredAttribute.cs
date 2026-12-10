// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Routing;

// ============================================================================

namespace KKApp.Identity.Server.Helpers;

/// <summary>
/// Lets several actions share one route and picks the one whose submit button was pressed
/// (<c>name="submit.Accept"</c> / <c>name="submit.Deny"</c> on the consent form).
/// Same helper as the official OpenIddict samples.
/// </summary>
public sealed class FormValueRequiredAttribute(string name) : ActionMethodSelectorAttribute
{
    public override bool IsValidForRequest(RouteContext context, ActionDescriptor action)
    {
        var request = context.HttpContext.Request;

        if (!HttpMethods.IsPost(request.Method) && !HttpMethods.IsPut(request.Method) && !HttpMethods.IsPatch(request.Method))
            return false;

        if (string.IsNullOrEmpty(request.ContentType) ||
            !request.ContentType.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
            return false;

        return !string.IsNullOrEmpty(request.Form[name]);
    }
}
