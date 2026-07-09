using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq.AutoMock;
using SteamCurrencyAPI.Interfaces;
using SteamCurrencyAPI.Services;
using Xunit;

namespace SteamCurrencyAPI.Tests.Services
{
    public class CurrencyGetValueServiceTest
    {
        private CurrencyGetValueService Sut { get; set; }
        private AutoMocker _Mocker { get; set; }

        public CurrencyGetValueServiceTest()
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var config = builder.Build();

            var services = new ServiceCollection();
            services.AddHttpClient("SteamAPI", client =>
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "Mozilla/5.0 (compatible; SteamCurrencyAPI/1.0)");
            });
            var serviceProvider = services.BuildServiceProvider();

            _Mocker = new AutoMocker();

            _Mocker.Use(config);
            _Mocker.Use<IConfiguration>(config);
            _Mocker.Use(serviceProvider.GetRequiredService<IHttpClientFactory>());

            Sut = _Mocker.CreateInstance<CurrencyGetValueService>();
        }

        [Fact]
        public async Task GetSteamRateTest()
        {
            var result = await Sut.GetSteamRate("USD");

            Assert.Equal(1m, result);
        }

        [Fact]
        public async Task GetSteamRate_RUB_ReturnsPositiveRate()
        {
            var result = await Sut.GetSteamRate("RUB");

            Assert.True(result > 0);
        }
    }
}
