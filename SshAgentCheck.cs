namespace WinScpSyncHelper;

public static class SshAgentCheck
{
    public static bool IsAgentPipeConfigured() =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SSH_AUTH_SOCK"))
        || OperatingSystem.IsWindows();
}
