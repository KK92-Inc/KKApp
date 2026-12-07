// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class ScopesExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddScopes()
        {
            builder.Services.AddSingleton(TimeProvider.System);
            return builder;
        }
    }
}