namespace WinScpSyncHelper;

public enum TransferProtocol
{
    Sftp,
    Scp,
    Ftps,
    S3,
    WebDav,
}

public sealed record SessionProfile(
    TransferProtocol Protocol,
    string HostName,
    int Port,
    string UserName,
    bool UseOpenSshAgent
)
{
    public string ToOpenCommand()
    {
        var scheme = Protocol.ToString().ToLowerInvariant();
        return $"open {scheme}://{UserName}@{HostName}:{Port}/";
    }
}
