// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Repository.Shell;

var builder = Host.CreateApplicationBuilder(args);

// public class Program
// {
//     private static async Task Main(string[] args)
//     {
//         // Loads environment variables written by the container entrypoint into
//         // /etc/sshenv. Required because sshd strips the environment before exec'ing
//         // AuthorizedKeysCommand or a forced command.
//         const string PATH = "/etc/sshenv";
//         if (!File.Exists(PATH))
//         {
//             Console.Error.Write("Missing /etc/sshenv, this is a bug.\n");
//             Environment.Exit(1);
//         }

//         var text = await File.ReadAllTextAsync(PATH);
//         foreach (var line in text.Split('\n'))
//         {
//             var i = line.IndexOf('=');
//             if (i > 0) Environment.SetEnvironmentVariable(line[..i], line[(i + 1)..]);
//         }

//         await ProcessAsync();
//     }

//     private static async Task ProcessAsync()
//     {
//         var command = Environment.GetEnvironmentVariable("SSH_ORIGINAL_COMMAND");
        
//         var user = Environment.GetEnvironmentVariable("USER");
//         if (string.IsNullOrEmpty(user))
//         {
//             Console.Error.Write($"[ERR]: {message ?? "Unknown Error"}\n");
//             return;
//         }
//     }
// }


// ============================================================================



// var user = Environment.GetEnvironmentVariable("USER");
// if (string.IsNullOrEmpty(user))
// {
//     Console.Error.Write($"[ERR]: {message ?? "Unknown Error"}\n");
//     return;
// }



// var root = Environment.GetEnvironmentVariable("REPOSITORY_DIRECTORY");
// var command = Environment.GetEnvironmentVariable("SSH_ORIGINAL_COMMAND");

// if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(command))
// {

// }

// if (string.IsNullOrEmpty(command))
// {
// 	Console.Write(HEADER);
// 	Console.WriteLine($"Hey {user}, welcome to the KKShell server!");
// 	Console.WriteLine("You shall not pass, there is no Access.\n\nGoodbye!");
// 	return;
// }