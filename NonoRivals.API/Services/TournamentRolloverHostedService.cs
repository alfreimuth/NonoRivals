namespace NonoRivals.API.Services
{
    public class TournamentRolloverHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TournamentRolloverHostedService> _logger;

        public TournamentRolloverHostedService(
            IServiceScopeFactory scopeFactory,
            ILogger<TournamentRolloverHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var rolloverService = scope.ServiceProvider.GetRequiredService<ITournamentRolloverService>();
                    await rolloverService.ProcessExpiredTournamentsAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Tournament rollover background pass failed.");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
