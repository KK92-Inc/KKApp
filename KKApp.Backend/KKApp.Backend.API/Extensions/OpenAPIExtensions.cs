// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.OpenApi;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class OpenAPIExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddOpenAPI()
        {
            builder.Services.AddOpenApi(o =>
            {
                // o.AddDocumentTransformer<InfoDocumentTransformer>();
                // o.AddDocumentTransformer<BearerDocumentTransformer>();
                // o.AddSchemaTransformer<RequiredDiscriminatorTransformer>();
                // o.AddSchemaTransformer<BreakRuleCircularRefTransformer>();
                // o.AddOperationTransformer<BasicResponsesOperationTransformer>();

                // Register the Keycloak OAuth2 security scheme.
                // Uses Authorization Code + PKCE instead of Implicit so that Scalar
                // can automatically refresh expired tokens without re-authenticating.
                o.AddDocumentTransformer((document, context, token) =>
                {
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes?.TryAdd("OAuth2", new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OAuth2,
                        Flows = new OpenApiOAuthFlows
                        {
                            Implicit = new OpenApiOAuthFlow
                            {
                                TokenUrl = new Uri("http://keycloak-w2inc.dev.localhost:8080/realms/student/protocol/openid-connect/token"),
                                AuthorizationUrl = new Uri("http://keycloak-w2inc.dev.localhost:8080/realms/student/protocol/openid-connect/auth"),
                                Scopes = new Dictionary<string, string>
                                {
                                    { "openid", "Authenticate using Keycloak" },
                                    { "profile", "Access user profile information" },
                                    { "email", "Access user email address" },
                                    { "roles", "Access user roles" },
                                    { "workspace", "Access workspace related endpoints" },
                                    { "evaluation", "Access evaluation related endpoints" },
                                    { "subscription", "Access subscription related endpoints" },
                                    { "repository", "Access repository related endpoints" },
                                    { "user", "Access basic user profile information" }
                                }
                            }
                        }
                    });
                    return Task.CompletedTask;
                });
            });
            return builder;
        }
    }
}