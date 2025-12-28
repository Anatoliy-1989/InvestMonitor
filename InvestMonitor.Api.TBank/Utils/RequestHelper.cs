using Google.Protobuf.WellKnownTypes;
using Invest.Data.Models.TradeModels;
using InvestMonitor.Api.TBank.Extentions;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkoff.InvestApi.V1;

//using Tinkoff.InvestApi.V1;
using static Google.Rpc.Context.AttributeContext.Types;

namespace InvestMonitor.Api.TBank.Utils
{
    internal class RequestHelper
    {
        InvestAccount Account { get; set; }

        internal RequestHelper(InvestAccount account)
        {
            Account = account;
        }

        public PostOrderRequest CreatePostOrderRequest(InvestShare instrument, double price, int amount)
            => CreatePostOrderRequest(instrument, price.ToQuotation(), amount);

        public PostOrderRequest CreatePostOrderRequest(InvestShare instrument, Quotation price, int amount)
        { 
            return new PostOrderRequest()
            {
                OrderType = OrderType.Limit,
                AccountId = Account.AccountId,
                Direction = OrderDirection.Buy,
                InstrumentId = instrument.Uid,
                Price = price,
                Quantity = amount,
                PriceType = PriceType.Unspecified,
                TimeInForce = TimeInForceType.TimeInForceFillOrKill, // Мгновенно купить
                OrderId = Guid.NewGuid().ToString(), // Для идемпотентности
            };
        }

        internal GetCandlesRequest CreateCandlesRequest(string instrumentId, DateTime from, DateTime to)
        {
            return new GetCandlesRequest()
            {
                InstrumentId = instrumentId,
                Interval = CandleInterval._5Sec,
                From = from.ToUniversalTime().ToTimestamp(),
                To = to.ToUniversalTime().ToTimestamp()
            };
        }
    }
}
