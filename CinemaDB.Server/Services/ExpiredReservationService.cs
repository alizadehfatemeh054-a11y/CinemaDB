using Microsoft.EntityFrameworkCore;
using CinemaDB.Server.Data;

namespace CinemaDB.Server.Services
{
    public class ExpiredReservationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ExpiredReservationService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var db = scope.ServiceProvider
                        .GetRequiredService<CinemaDbContext>();

                    var now = DateTime.Now;

                    await db.Tickets
                        .Where(t =>
                            t.TicketStatus == "Reserved" &&
                            t.ReservedUntil <= now)
                        .ExecuteUpdateAsync(update =>
                            update.SetProperty(
                                t => t.TicketStatus,
                                "Expired"),
                            stoppingToken);
                }

                await Task.Delay(
                    TimeSpan.FromMinutes(1),
                    stoppingToken);
            }
        }
    }
}