using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;

namespace InvestMonitor.Api.Contracts
{
    public interface IDataProvider
    {
        Task<InvestDataPoint[]> GetPointsAsync(InvestShare instrument, DateTime from, DateTime to);

        Task<InvestShare[]> GetSharesAsync();

        Task Buy(InvestShare instrument, double price, int amount);
     }
}
