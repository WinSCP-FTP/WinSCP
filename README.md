# WinSCP

Open-source **WinSCP `6.7.2`** (`winscp/winscp`, Windows file transfer & directory synchronization client) companion automation profile supporting **SFTP, FTP, FTPS, SCP, Amazon S3, and WebDAV**. Features enhanced **local-to-local directory synchronization**, built-in **OpenSSH `ssh-agent`** authentication, expanded Windows dark theme dialogs, experimental 64-bit builds, and .NET assembly scripting.

<p align="center">
<img width="761" height="617" alt="images1" src="https://github.com/user-attachments/assets/cb5d7b5a-f3ad-4b3f-9e88-b75b42e0f8dd" />
<img width="736" height="459" alt="images2" src="https://github.com/user-attachments/assets/ba3340ec-612a-43cf-95e7-23e6f8c9cabe" />


## Dual-Pane SFTP, Local Sync, and OpenSSH Agent
- **Protocol & session profiles**: configures SFTP-3, FTPS, SCP, WebDAV, and Amazon S3 session targets alongside OpenSSH `ssh-agent` forwarding in [`SessionProfile.cs`](files/SessionProfile.cs) and [`SshAgentCheck.cs`](files/SshAgentCheck.cs).
- **Synchronization modes**: supports Remote, Local, and Both mirror/timestamp directory sync plans in [`SyncPlan.cs`](files/SyncPlan.cs).

<p align="center">
<img width="646" height="392" alt="images3" src="https://github.com/user-attachments/assets/cd1be927-ffb9-4522-9965-d71c72032a20" />


## C# .NET 8 Session Profile and Sync Automation
1. Generates reproducible WinSCP scripting commands (`open sftp://...`, `synchronize remote ...`) from strongly typed .NET 8 records inside [`Program.cs`](files/Program.cs).
2. Run locally with `dotnet run --project files/WinScpSyncHelper.csproj -- --protocol sftp --host server.example.com`.
<img width="536" height="524" alt="images4" src="https://github.com/user-attachments/assets/8edafcdb-1975-41c6-8431-6c1493c88c6a" />
