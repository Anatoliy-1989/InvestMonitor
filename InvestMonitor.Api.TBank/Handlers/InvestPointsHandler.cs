using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts;
using Invest.Repository.Contracts.Models;
using InvestMonitor.Api.TBank.Extentions;
using InvestMonitor.Api.TBank.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkoff.InvestApi;
using Tinkoff.InvestApi.V1;

namespace InvestMonitor.Api.TBank.Handlers
{
    public class InvestPointsHandler : IDisposable
    {
        private const int MaxHoursRequestPeriod = 2;

        private IRepository Repository { get; set; }
        private RequestHelper RequestHelper { get; set; }
        private InvestApiClient ApiClient { get; set; }

        internal InvestPointsHandler(IRepository repository, RequestHelper requestHelper, InvestApiClient apiClient)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
            RequestHelper = requestHelper ?? throw new ArgumentNullException(nameof(requestHelper));
            ApiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        internal async Task<InvestDataPoint[]> GetPointsAsync(InvestShare instrument, DateTime from, DateTime to)
        {
            var response = await GetPointsFromRepository(instrument, from, to);

            if (response.IsCovering)
            {
                return response.Points.ToArray();
            }
            else
            {
                foreach (var missingRange in response.MissingRanges)
                {
                    var span = missingRange.To - missingRange.From;
                    if (span.Hours > MaxHoursRequestPeriod)
                    {
                        foreach (var rangeChunk in SplitDateRangeByHours(from, to, MaxHoursRequestPeriod))
                        {
                            await GetAndAddPeriodToRepositoryAsync(instrument, rangeChunk.Start, rangeChunk.End);
                        }
                    }
                    else
                    {
                        await GetAndAddPeriodToRepositoryAsync(instrument, from, to);
                    }
                }

                response = await GetPointsFromRepository(instrument, from, to);

                if (!response.IsCovering)
                {
                    throw new Exception("Misssing ranges detected after filling date spaces!");
                }

                return response.Points.ToArray();
            }
        }

        private async Task<InvestDataPoint[]> GetPointsFromBroker(InvestShare instrument, DateTime from, DateTime to)
        {
            var request = RequestHelper.CreateCandlesRequest(instrument.Uid, from, to);

            GetCandlesResponse response;

            try
            {
                response = await ApiClient.MarketData.GetCandlesAsync(request);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw;
            }

            var result = response.Candles.Select(x =>
                new InvestDataPoint()
                {
                    YPrice = x.Close.ToFloat(),
                    XDateTime = x.Time.ToDateTime().ToLocalTime(),
                }).ToArray();

            return result;
        }

        private async Task GetAndAddPeriodToRepositoryAsync(InvestShare instrument, DateTime from, DateTime to)
        {
            var points = await GetPointsFromBroker(instrument, from, to);
            await AddPeriodToRepositoryAsync(instrument, points, from, to);
        }

        private async Task AddPeriodToRepositoryAsync(InvestShare instrument, InvestDataPoint[] points, DateTime from, DateTime to)
        {
            var addPeriodRequest = new AddPeriodRequest()
            {
                Instrument = instrument,
                Points = points,
                Range = new DateRange()
                {
                    From = from,
                    To = to
                }
            };

            await Repository.AddPeriodAsync(addPeriodRequest);
        }

        public static IEnumerable<(DateTime Start, DateTime End)> SplitDateRangeByHours(DateTime start, DateTime end, int hourInterval)
        {
            DateTime current = start;
            while (current < end)
            {
                DateTime next = current.AddHours(hourInterval);

                // Ensure the last portion doesn't exceed the end boundary
                if (next > end)
                { 
                    next = end; 
                }

                yield return (current, next);
                current = next;
            }
        }

        private async Task<GetPeriodResponse> GetPointsFromRepository(InvestShare instrument, DateTime from, DateTime to)
        {
            return await this.Repository.GetPeriodAsync(instrument, from, to);
        }

        public void Dispose()
        {
            if (Repository != null)
            {
                Repository.Dispose();
            }
        }
    }
}
