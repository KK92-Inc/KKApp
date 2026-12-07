// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

// ============================================================================

namespace KKApp.Identity.Abstractions.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddKKAppPermissions()
        {
            services.AddAuthorization(options =>
            {
                foreach (var permission in ApplicationPermissions.All)
                {
                    options.AddPolicy(permission, policy => policy
                        .RequireAuthenticatedUser()
                        .AddRequirements(new PermissionRequirement(permission)));
                }
            });

            services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
            return services;
        }
    }
}