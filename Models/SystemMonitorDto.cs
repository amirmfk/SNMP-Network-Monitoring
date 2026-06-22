namespace SnmpMonitor.Models;

public class SystemMonitorDto
{
    public CpuDto Cpu { get; set; } = new();
    public MemoryDto Memory { get; set; } = new();
    public List<DiskDto> Disks { get; set; } = new();
    public TemperatureDto Temperature { get; set; } = new();
}

public class CpuDto
{
    public double AverageUsagePercent { get; set; }
    public List<double> CoreUsagesPercent { get; set; } = new();
}

public class MemoryDto
{
    public long TotalKb { get; set; }
    public long AvailableKb { get; set; }
    public long UsedKb { get; set; }
    public double UsedPercent { get; set; }
}

public class DiskDto
{
    public string Path { get; set; } = "";
    public long TotalKb { get; set; }
    public long UsedKb { get; set; }
    public long AvailableKb { get; set; }
    public double UsedPercent { get; set; }
}

public class TemperatureDto
{
    public bool IsAvailable { get; set; }
    public double? Celsius { get; set; }
    public string Message { get; set; } = "";
}
