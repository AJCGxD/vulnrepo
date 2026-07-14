namespace PatchPortal.Models.Enums
{
    public enum UserRole
    {
        Admin,
        Engineer,
        Manager,
        SecurityAnalyst
    }

    public enum AssetType
    {
        ApplicationServer,
        DatabaseServer,
        Firewall,
        LinuxServer,
        WebServer
    }

    public enum Criticality
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum Severity
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum VulnerabilityStatus
    {
        Open,
        InProgress,
        Mitigated
    }

    public enum DeploymentStatus
    {
        Pending,
        Scheduled,
        Successful
    }
}