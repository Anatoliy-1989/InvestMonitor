using Invest.Strategies.Contracts;
using InvestMonitor.Api.Contracts;

namespace Invest.Trader
{
    public class TradeManager
    {
        private IDataProvider DataProvider;
        public IStrategy Strategy { get; set; }

        public TradeManager(IDataProvider dataProvider)
        { 
            this.DataProvider = dataProvider;
        }

        public void TestBuy()
        {
            
        }
    }
}
