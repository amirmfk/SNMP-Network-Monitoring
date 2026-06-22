using Microsoft.AspNetCore.Mvc;
using SnmpMonitor.Services;

namespace SnmpMonitor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonitoringController : ControllerBase
{
    private readonly ISnmpMonitoringService _monitoringService;

    public MonitoringController(ISnmpMonitoringService monitoringService)
    {
        _monitoringService = monitoringService;
    }

    [HttpGet("system")]
    public IActionResult GetSystemStatus()
    {
        var status = _monitoringService.GetSystemStatus();

        return Ok(status);
    }

    [HttpGet("cpu")]
    public IActionResult GetCpu()
    {
        var status = _monitoringService.GetSystemStatus();

        return Ok(status.Cpu);
    }

    [HttpGet("memory")]
    public IActionResult GetMemory()
    {
        var status = _monitoringService.GetSystemStatus();

        return Ok(status.Memory);
    }

    [HttpGet("disks")]
    public IActionResult GetDisks()
    {
        var status = _monitoringService.GetSystemStatus();

        return Ok(status.Disks);
    }

    [HttpGet("temperature")]
    public IActionResult GetTemperature()
    {
        var status = _monitoringService.GetSystemStatus();

        return Ok(status.Temperature);
    }
}
