namespace SnmpMonitor.Options;

public class SnmpOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 161;
    public string Community { get; set; } = "public";
    public int TimeoutMilliseconds { get; set; } = 5000;
}
