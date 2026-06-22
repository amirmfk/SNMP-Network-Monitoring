using Lextm.SharpSnmpLib;
using Lextm.SharpSnmpLib.Messaging;
using Microsoft.Extensions.Options;
using SnmpMonitor.Models;
using SnmpMonitor.Options;
using System.Globalization;
using System.Net;

namespace SnmpMonitor.Services;

public interface ISnmpMonitoringService
{
    SystemMonitorDto GetSystemStatus();
}

public class SnmpMonitoringService : ISnmpMonitoringService
{
    private readonly SnmpOptions _options;

    public SnmpMonitoringService(IOptions<SnmpOptions> options)
    {
        _options = options.Value;
    }

    public SystemMonitorDto GetSystemStatus()
    {
        return new SystemMonitorDto
        {
            Cpu = GetCpuStatus(),
            Memory = GetMemoryStatus(),
            Disks = GetDiskStatus(),
            Temperature = GetTemperatureStatus()
        };
    }

    private CpuDto GetCpuStatus()
    {
        const string hrProcessorLoadOid = "1.3.6.1.2.1.25.3.3.1.2";

        var variables = Walk(hrProcessorLoadOid);

        var coreUsages = variables
            .Select(v => ToDouble(v.Data.ToString()))
            .Where(v => v >= 0)
            .ToList();

        return new CpuDto
        {
            CoreUsagesPercent = coreUsages,
            AverageUsagePercent = coreUsages.Count == 0
                ? 0
                : Math.Round(coreUsages.Average(), 2)
        };
    }

    private MemoryDto GetMemoryStatus()
    {
        const string memTotalRealOid = "1.3.6.1.4.1.2021.4.5.0";
        const string memAvailRealOid = "1.3.6.1.4.1.2021.4.6.0";

        var totalKb = ToLong(Get(memTotalRealOid));
        var availableKb = ToLong(Get(memAvailRealOid));

        var usedKb = totalKb - availableKb;

        var usedPercent = totalKb <= 0
            ? 0
            : usedKb * 100.0 / totalKb;

        return new MemoryDto
        {
            TotalKb = totalKb,
            AvailableKb = availableKb,
            UsedKb = usedKb,
            UsedPercent = Math.Round(usedPercent, 2)
        };
    }

    private List<DiskDto> GetDiskStatus()
    {
        const string dskPathOid = "1.3.6.1.4.1.2021.9.1.2";
        const string dskTotalOid = "1.3.6.1.4.1.2021.9.1.6";
        const string dskAvailOid = "1.3.6.1.4.1.2021.9.1.7";
        const string dskUsedOid = "1.3.6.1.4.1.2021.9.1.8";
        const string dskPercentOid = "1.3.6.1.4.1.2021.9.1.9";

        var paths = Walk(dskPathOid);
        var totals = Walk(dskTotalOid);
        var avails = Walk(dskAvailOid);
        var useds = Walk(dskUsedOid);
        var percents = Walk(dskPercentOid);

        var disks = new List<DiskDto>();

        for (var i = 0; i < paths.Count; i++)
        {
            disks.Add(new DiskDto
            {
                Path = paths.ElementAtOrDefault(i)?.Data.ToString() ?? "",
                TotalKb = ToLong(totals.ElementAtOrDefault(i)?.Data.ToString()),
                AvailableKb = ToLong(avails.ElementAtOrDefault(i)?.Data.ToString()),
                UsedKb = ToLong(useds.ElementAtOrDefault(i)?.Data.ToString()),
                UsedPercent = ToDouble(percents.ElementAtOrDefault(i)?.Data.ToString())
            });
        }

        return disks;
    }

    private TemperatureDto GetTemperatureStatus()
    {
        const string customTemperatureOid = "1.3.6.1.4.1.2021.7890.1.0";

        try
        {
            var rawValue = Get(customTemperatureOid);
            var temperature = ToDouble(rawValue);

            if (temperature <= 0)
            {
                return new TemperatureDto
                {
                    IsAvailable = false,
                    Celsius = null,
                    Message = "Temperature OID responded but value is invalid."
                };
            }

            return new TemperatureDto
            {
                IsAvailable = true,
                Celsius = Math.Round(temperature, 2),
                Message = "Temperature is available through custom SNMP extend OID."
            };
        }
        catch
        {
            return new TemperatureDto
            {
                IsAvailable = false,
                Celsius = null,
                Message = "Temperature is not available."
            };
        }
    }

    private string Get(string oid)
    {
        var endpoint = GetEndpoint();

        var result = Messenger.Get(
            VersionCode.V2,
            endpoint,
            new OctetString(_options.Community),
            new List<Variable>
            {
                new(new ObjectIdentifier(oid))
            },
            _options.TimeoutMilliseconds
        );

        return result.FirstOrDefault()?.Data.ToString() ?? "";
    }

    private IList<Variable> Walk(string oid)
    {
        var endpoint = GetEndpoint();
        var variables = new List<Variable>();

        Messenger.Walk(
            VersionCode.V2,
            endpoint,
            new OctetString(_options.Community),
            new ObjectIdentifier(oid),
            variables,
            _options.TimeoutMilliseconds,
            WalkMode.WithinSubtree
        );

        return variables;
    }

    private IPEndPoint GetEndpoint()
    {
        return new IPEndPoint(IPAddress.Parse(_options.Host), _options.Port);
    }

    private static long ToLong(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        var cleaned = ExtractNumericValue(value);

        return long.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0;
    }

    private static double ToDouble(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        var cleaned = ExtractNumericValue(value);

        return double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0;
    }

    private static string ExtractNumericValue(string value)
    {
        return new string(
            value
                .Trim()
                .Replace("\"", "")
                .Where(c => char.IsDigit(c) || c == '.' || c == '-')
                .ToArray()
        );
    }
}
