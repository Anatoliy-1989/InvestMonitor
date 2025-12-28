using Invest.Data.Models.AnalyticModels;
using Invest.Strategies.Models;

namespace Invest.Strategies.Contracts
{
    public interface IStrategy
    {
        TradeParameters TradeParameters { get; set; }
        IEnumerable<InvestLine> AnalyzePoints(InvestDataPoint[] points);

        bool ItIsTimeToBuy(ArraySegment<InvestDataPoint> points);
    }
}
