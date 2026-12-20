using WinScpSyncHelper;

var host = args.Length >= 4 && args[2] == "--host" ? args[3] : "sftp.example.com";
var session = new SessionProfile(TransferProtocol.Sftp, host, 22, "deploy", UseOpenSshAgent: true);
var sync = new SyncPlan(@"D:\Sites\wiki", "/srv/www/wiki", "remote", MirrorDelete: false, ComparisonCriteria: "time");

Console.WriteLine($"# WinSCP 6.7.2 automation script (OpenSSH agent ready: {SshAgentCheck.IsAgentPipeConfigured()})");
Console.WriteLine(session.ToOpenCommand());
Console.WriteLine(sync.ToScriptLine());
Console.WriteLine("exit");
