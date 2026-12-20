namespace WinScpSyncHelper;

public sealed record SyncPlan(
    string LocalPath,
    string RemotePath,
    string Direction,
    bool MirrorDelete,
    string ComparisonCriteria
)
{
    public string ToScriptLine()
    {
        var deleteFlag = MirrorDelete ? " -delete" : string.Empty;
        return $"synchronize {Direction}{deleteFlag} -criteria={ComparisonCriteria} "{LocalPath}" "{RemotePath}"";
    }
}
