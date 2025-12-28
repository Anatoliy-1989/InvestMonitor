using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts.Models;

namespace Invest.Repository.Contracts
{
    public interface IRepository : IDisposable
    {
        Task<GetPeriodResponse> GetPeriodAsync(InvestInstrument instrument, DateTime from, DateTime to);
        Task AddPeriodAsync(AddPeriodRequest addPeriodRequest, CancellationToken cancellationToken);
        Task<IEnumerable<InvestInstrument>> GetInstrumentsAsync();
        Task AddInstrumentsAsync(IEnumerable<InvestInstrument> investShares, CancellationToken cancellationToken);
    }
}
