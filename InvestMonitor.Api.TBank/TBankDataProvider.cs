using Google.Api;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Invest.Data.Extentions;
using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts;
using InvestMonitor.Api.Contracts;
using InvestMonitor.Api.TBank.Extentions;
using InvestMonitor.Api.TBank.Handlers;
using InvestMonitor.Api.TBank.Utils;
using Microsoft.VisualStudio.Threading;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using Tinkoff.InvestApi;
using Tinkoff.InvestApi.V1;

namespace InvestMonitor.Api.TBank
{
    public class TBankDataProvider : IDataProvider, IDisposable
    {

        string sandboxToken = "t.6NXlSW1CzfXFHhVbkLitmJXYuBOrP9ajuoIUjxbV5FwuQntX_paDVVO3tRkF54E49h77qg3_cJwpiN1ETqcaJA";
        string warToken = "t._sLRTYs2MlBNm94wmAK0n8KCGXw3kleGOKdlJZ4dOyIfPprbUTfAF-Xn5yQTOKrHHpME_VF-TjPT7-m7oiLMcQ";
        string token;

        private bool IsSandbox => token.Equals(sandboxToken);

        private InvestApiClient ApiClient { get; set; }

        private AsyncLazy<InvestAccount> Account { get; set; }

        private AsyncLazy<PortfolioResponse> Portfolio { get; set; }

        private AsyncLazy<TradeOperationsHandler> TradeOperationsHandler { get; set; }
        private AccountsHandler AccountsHandler { get; set; }

        private InstrumentsHandler InstrumentsHandler { get; set; }

        private AsyncLazy<RequestHelper> RequestHelper { get; set; }

        private AsyncLazy<InvestPointsHandler> InvestPointsHandler { get; set; }

        public TBankDataProvider(IRepository repository)
        {
            this.token = warToken;
            this.InitializeHandlers(repository);
        }

        private void InitializeHandlers(IRepository repository)
        {
            ApiClient = InvestApiClientFactory.Create(token);
            AccountsHandler = new AccountsHandler(ApiClient, IsSandbox);
            InstrumentsHandler = new InstrumentsHandler(ApiClient, repository);

            Account = new AsyncLazy<InvestAccount>(async () => await AccountsHandler.GetAccountAsync());
            Account.GetValueAsync();

            Portfolio = new AsyncLazy<PortfolioResponse>(async () => await AccountsHandler.GetPortfolio());
            Portfolio.GetValueAsync();

            RequestHelper = new AsyncLazy<RequestHelper>(async () => new RequestHelper(await Account.GetValueAsync()));
            RequestHelper.GetValueAsync();

            TradeOperationsHandler = new AsyncLazy<TradeOperationsHandler>(async () =>
                new TradeOperationsHandler(
                    ApiClient,
                    await RequestHelper.GetValueAsync(),
                    IsSandbox));
            TradeOperationsHandler.GetValueAsync();

            this.InvestPointsHandler = new AsyncLazy<InvestPointsHandler>(async () => new InvestPointsHandler(repository, await RequestHelper.GetValueAsync(), ApiClient));
        }

        public async Task<InvestShare[]> GetSharesAsync()
        {
            return await InstrumentsHandler.GetSharesAsync();
        }

        public async Task<InvestDataPoint[]> GetPointsAsync(InvestShare instrument, DateTime from, DateTime to)
        {
            var handler = await this.InvestPointsHandler.GetValueAsync();
            return await handler.GetPointsAsync(instrument, from, to);
        }

        public async Task Buy(InvestShare instrument, double price, int amount)
        {
            var orderResponce = await (await TradeOperationsHandler.GetValueAsync()).PlaceOrderForceFill(instrument, price, amount);

            if (orderResponce.ExecutionReportStatus != OrderExecutionReportStatus.ExecutionReportStatusFill)
            {
                var state = await WaitForBuyAsync(orderResponce, 5);

                // set sell order
                // wait // 1,1,1,5,10,15,25,60 seconds

                return;
            }
            else if (orderResponce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusFill)
            {
                return;
            }

            throw new Exception($"Buy State={orderResponce.ExecutionReportStatus}");

            // Wait for selling moment
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusFill; Ok

            // Get amount. Continue as standard buy. Wait for selling moment
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusPartiallyfill; // HZ

            // wait every x(1) second (Check status)
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusNew; // wait

            // Move along
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusCancelled; // Move along
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusRejected; // Move along

            // throw error
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusUnspecified; // HZ

            // Wait for selling moment
            // responce.ExecutionReportStatus == OrderExecutionReportStatus.ExecutionReportStatusFill; Ok


        }

        private async Task<OrderState> WaitForBuyAsync(PostOrderResponse orderResponce, int waitTimeSeconds)
        {
            var reportStatus = orderResponce.ExecutionReportStatus;

            var account = await Account.GetValueAsync();

            var orderStateRequest = new GetOrderStateRequest()
            {
                OrderId = orderResponce.OrderRequestId,
                
                AccountId = account.AccountId,
                OrderIdType = OrderIdType.Request,
            };

            OrderState state = null;

            var waitPeriodseconds = 1;

            var trys = waitTimeSeconds / waitPeriodseconds;
            var @try = 0;

            while (reportStatus == OrderExecutionReportStatus.ExecutionReportStatusNew)
            {
                @try++;
                if (@try >= trys)
                {
                    break;
                }

                await Task.Delay(waitPeriodseconds * 1000);

                if (IsSandbox)
                {
                    state = await ApiClient.Sandbox.GetSandboxOrderStateAsync(orderStateRequest);
                }
                else
                {
                    state = await ApiClient.Orders.GetOrderStateAsync(orderStateRequest);
                    // state.AveragePositionPrice // analyze
                }

                reportStatus = state.ExecutionReportStatus;

                switch (reportStatus)
                { 
                    case OrderExecutionReportStatus.ExecutionReportStatusFill:
                        return state; // OK
                    case OrderExecutionReportStatus.ExecutionReportStatusUnspecified:
                        throw new Exception($"WaitForSell {orderResponce.OrderId} ExecutionReportStatusUnspecified");
                    case OrderExecutionReportStatus.ExecutionReportStatusRejected:
                        return state;
                    case OrderExecutionReportStatus.ExecutionReportStatusCancelled:
                        return state;
                    case OrderExecutionReportStatus.ExecutionReportStatusPartiallyfill:
                        throw new Exception($"WaitForSell {orderResponce.OrderId} ExecutionReportStatusPartiallyfill");
                    default:
                        continue; // Continue to wait
                }
            }

            throw new Exception("Wait to long to buy");
        }

        

        public async Task<double> TestTrade(InvestShare instrument, DateTime? startDate = null, DateTime? endDate = null, double maxSummToTrade = 0)
        {
            var percentDifference = .2F;

            var pricesRequest = new GetLastPricesRequest();

            pricesRequest.InstrumentId.Add(instrument.Uid);

            var pricesRresponse = await ApiClient.MarketData.GetLastPricesAsync(pricesRequest);

            if (pricesRresponse.LastPrices.FirstOrDefault(x => x.InstrumentUid == instrument.Uid) is var lastPrice && lastPrice == null)
            {
                throw new Exception($"Error while trying aquire LastPrice {instrument.Uid}");
            }

            var amount = 1;
            double price = lastPrice.Price.ToFloat();
            

            if (maxSummToTrade != 0)
            {
                amount = (int)Math.Round(maxSummToTrade / price, MidpointRounding.ToZero);
            }

            await Buy(instrument, price, amount);

            throw new NotImplementedException();
        }

        public void Dispose()
        {
            if(this.InvestPointsHandler.IsValueCreated)
            {
                this.InvestPointsHandler.GetValue().Dispose();
            }
        }
    }
}
