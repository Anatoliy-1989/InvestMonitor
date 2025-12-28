using InvestMonitor.Api.TBank.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkoff.InvestApi;
using Tinkoff.InvestApi.V1;
using Invest.Data.Extentions;
using InvestMonitor.Api.TBank.Utils;
using Invest.Data.Models.TradeModels;

namespace InvestMonitor.Api.TBank.Handlers
{
    public class TradeOperationsHandler
    {
        private InvestApiClient ApiClient { get; set; }

        private bool IsSandbox { get; set; }

        private RequestHelper RequestHelper { get; set; } 

        internal TradeOperationsHandler(InvestApiClient apiClient, RequestHelper requestHelper, bool isSabdbox)
        {
            ApiClient = apiClient;
            IsSandbox = isSabdbox;
            RequestHelper = requestHelper;
        }

        internal async Task<PostOrderResponse> PlaceOrderForceFill(InvestShare instrument, double price, int amount)
        {
            var request = RequestHelper.CreatePostOrderRequest(instrument, price, amount);

            try
            {
                if (IsSandbox)
                {
                    return await ApiClient.Sandbox.PostSandboxOrderAsync(request);
                }
                else
                {
                    return await ApiClient.Orders.PostOrderAsync(request);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private Quotation GetInstrumentPrice(Share instrument, double price, OrderDirection direction)
        {
            var minPriceIncrement = instrument.MinPriceIncrement.ToDouble();
            switch (direction)
            {
                case OrderDirection.Buy:
                    return price.RoundDown(minPriceIncrement).ToQuotation();
                case OrderDirection.Sell:
                    return price.RoundUp(minPriceIncrement).ToQuotation();
                default:
                    throw new Exception("Неизвестное направление ордера");
            }
        }

        
    }
}
