using InventoryManagement.Core.Services;

namespace InventoryManagement.SyncService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ExportService _exportService;
    private readonly EArchiveService _eArchiveService;

    public Worker(ILogger<Worker> logger, ExportService exportService, EArchiveService eArchiveService)
    {
        _logger = logger;
        _exportService = exportService;
        _eArchiveService = eArchiveService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Background sync running at: {time}", DateTimeOffset.Now);
            // Sync logic + mock e-archive invoice push
            var invoiceId = await _eArchiveService.CreateInvoiceAsync(new Core.Models.Product(), 1);
            _logger.LogInformation("E-Archive invoice created: {id}", invoiceId);
            await Task.Delay(30000, stoppingToken);
        }
    }
}
