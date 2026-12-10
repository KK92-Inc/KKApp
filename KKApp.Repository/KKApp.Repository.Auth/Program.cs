// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Npgsql;
using System.Data;

// ============================================================================

const string Env = "/etc/sshenv";

// ============================================================================

if (args is not [var fingerprint, var type, var blob] || args.Any(string.IsNullOrWhiteSpace))
{
    Console.Error.WriteLine("Usage: auth.exe <fingerprint> <key-type> <key-blob>");
    return 1;
}

if (!File.Exists(Env))
{
    await Console.Error.WriteLineAsync("Missing /etc/sshenv, this is a bug in entrypoint.");
    return 1;
}

foreach (var line in await File.ReadAllLinesAsync(Env))
{
    var idx = line.IndexOf('=');
    if (idx > 0)
    {
        Environment.SetEnvironmentVariable(line[..idx], line[(idx + 1)..]);
    }
}

var cs = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrEmpty(cs))
{
    Console.Error.WriteLine("Requires: DATABASE_URL to be set");
    return 1;
}

return await FindUserAsync(cs, fingerprint) switch
{
    FoundUser(var login) => Authorize(login, type, blob),
    UserNotFound => Deny()
};

// ============================================================================

static int Authorize(string login, string keyType, string keyBlob)
{
    Console.Out.Write($"command=\"USER={login} /home/git/shell\",no-port-forwarding,no-X11-forwarding,no-agent-forwarding,no-pty {keyType} {keyBlob}\n");
    return 0;
}

static int Deny()
{
    Console.Error.WriteLine("Access Denied: User not found.");
    return 1;
}

static async Task<KeyLookupResult> FindUserAsync(string cs, string fingerprint)
{
    await using var dataSource = NpgsqlDataSource.Create(cs);
    await using var cmd = dataSource.CreateCommand(
    """
    SELECT u.login FROM tbl_ssh_key k
    JOIN tbl_user u ON k.user_id = u.id
    WHERE k.fingerprint = @fingerprint
    LIMIT 1
    """);

    cmd.Parameters.Add(new NpgsqlParameter("@fingerprint", DbType.String)
    {
        Value = fingerprint
    });

    await using var reader = await cmd.ExecuteReaderAsync();
    if (!await reader.ReadAsync())
        return new UserNotFound();
    return new FoundUser(reader.GetString(0));
}

// ============================================================================

file sealed record FoundUser(string Login);
file sealed record UserNotFound;

file readonly union KeyLookupResult(FoundUser, UserNotFound);