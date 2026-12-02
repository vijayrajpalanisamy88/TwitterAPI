using System;
using System.Collections.Generic;

/// <summary>
/// Reads credentials from environment variables so they are never stored in source control.
/// Run <c>secrets.local.ps1</c> (git-ignored, repo root) once per machine to set them.
/// </summary>
internal static class AppSecrets
{
    private static readonly HashSet<string> s_reported = new HashSet<string>();

    public static string Get(string name)
    {
        string value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrEmpty(value))
        {
            lock (s_reported)
            {
                if (s_reported.Add(name))
                {
                    Console.Error.WriteLine($"Warning: environment variable '{name}' is not set; calls that need it will fail.");
                }
            }

            return string.Empty;
        }

        return value;
    }
}
