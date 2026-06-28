using Quartz;
using SteamCurrencyAPI.Interfaces;
using SteamCurrencyAPI.Models;

namespace SteamCurrencyAPI.Jobs;

public class CurrencyUpdaterJob(
    ICurrencyDbContext currencyDbContext,
    ICurrencyGetValueService currencyGetValueService,
    ILogger<CurrencyUpdaterJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var currencies = await currencyDbContext.GetAllCurrenciesAsync();

        foreach (var currency in currencies)
        {
            try
            {
                var steamRate = await currencyGetValueService.GetSteamRate(currency.CurrencyCode);

                var currencyData = new CurrencyData()
                {
                    CurrencyPrice = steamRate,
                    DateAtUtc = DateTime.UtcNow
                };

                await currencyDbContext.AddCurrencyDateAsync(currency.CurrencyCode, currencyData);
                logger.LogInformation("Updated rate for {CurrencyCode}: {Rate}", currency.CurrencyCode, steamRate);

                await Task.Delay(500, context.CancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update rate for {CurrencyCode}", currency.CurrencyCode);
            }
        }
    }
}
