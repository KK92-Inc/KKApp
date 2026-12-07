// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

// ============================================================================

namespace KKApp.Identity.Server;

public static class Keys
{
    extension(OpenIddictServerBuilder server)
    {
        /// <summary>
        /// Production: provide <c>Identity:Keys:SigningPem</c> and <c>Identity:Keys:EncryptionPem</c>
        /// (RSA private keys, PEM) from a secret store. Development: throw-away certificates.
        /// Keys are what let the backend verify tokens (it fetches the public part from /.well-known/jwks),
        /// so losing or regenerating them invalidates every issued token.
        /// </summary>
        public OpenIddictServerBuilder AddKeys(IConfiguration config, IHostEnvironment env)
        {
            var signing = config["Identity:Keys:SigningPem"];
            var encryption = config["Identity:Keys:EncryptionPem"];

            if (!string.IsNullOrWhiteSpace(signing) && !string.IsNullOrWhiteSpace(encryption))
            {
                return server
                    .AddSigningKey(LoadKey(signing))
                    .AddEncryptionKey(LoadKey(encryption));
            }

            if (env.IsDevelopment())
            {
                return server
                    .AddDevelopmentSigningCertificate()
                    .AddDevelopmentEncryptionCertificate();
            }

            throw new InvalidOperationException("Identity:Keys:SigningPem and Identity:Keys:EncryptionPem must be configured outside Development.");
        }
    }

    private static RsaSecurityKey LoadKey(string pem)
    {
        // Kept alive for the lifetime of the process on purpose.
        var rsa = RSA.Create();
        rsa.ImportFromPem(pem);

        return new RsaSecurityKey(rsa)
        {
            KeyId = Base64UrlEncoder.Encode(SHA256.HashData(rsa.ExportSubjectPublicKeyInfo()))[..16]
        };
    }
}
