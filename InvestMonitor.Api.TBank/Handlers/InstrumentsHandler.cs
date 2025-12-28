using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts;
using Tinkoff.InvestApi;

namespace InvestMonitor.Api.TBank.Handlers
{
    internal class InstrumentsHandler
    {
        private InvestApiClient ApiClient { get; set; }
        private IRepository Repository { get; set; }

        internal InstrumentsHandler(InvestApiClient apiClient, IRepository repository)
        {
            ApiClient = apiClient;
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<InvestShare[]> GetSharesAsync()
        {
            var instruments = await Repository.GetInstrumentsAsync();
            if (!instruments.Any())
            {
                instruments = await GetSharesFromBrokerAsync();
                await Repository.AddInstrumentsAsync(instruments);
            }

            return instruments.ToArray();
        }

        private async Task<InvestShare[]> GetSharesFromBrokerAsync()
        {
            var sharesResponse = await ApiClient.Instruments.SharesAsync();
            var shares = sharesResponse.Instruments;

            var result = shares.Select(x =>
                new InvestShare()
                {
                    Currency = x.Currency.Equals("Rub", StringComparison.InvariantCultureIgnoreCase) ? Currencies.Rub :
                                x.Currency.Equals("Usd", StringComparison.InvariantCultureIgnoreCase) ? Currencies.Usd :
                                Currencies.Other,
                    Uid = x.Uid,
                    Name = x.Name,
                    Isin = x.Isin,
                }).ToArray();

            return result;
        }
    }
}
