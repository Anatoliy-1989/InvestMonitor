using Invest.Data.Extentions;
using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts;
using Invest.Repository.Contracts.Models;
using Invest.Repository.EntityFramework.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Invest.Repository.EntityFramework
{
    public class EntityFrameworkRepository : IRepository, IDisposable
    {
        private InvestlDbContext DbContext { get; set; }

        public EntityFrameworkRepository(InvestlDbContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public void Dispose()
        {
            DbContext?.Dispose();
        }

        public async Task AddInstrumentsAsync(IEnumerable<InvestInstrument> investShares, CancellationToken cancellationToken)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                DbContext.AddRange(investShares);
                await DbContext.SaveChangesAsync();
            }
        }

        public async Task AddPeriodAsync(AddPeriodRequest addPeriodRequest, CancellationToken cancellationToken)
        {
            var isin = addPeriodRequest.Instrument.Isin;

            var newRange = await GetNewRange(isin, addPeriodRequest.Range, cancellationToken);

            var existedPointsHash = (await GetExistedRangePoints(newRange, cancellationToken)).ToDictionary(x => x.DateTime);

            addPeriodRequest.Points.RemoveAll(x => existedPointsHash.ContainsKey(x.XDateTime));

            var newPricePoints = addPeriodRequest.Points.Select(x => 
                new InstrumentPrice() 
                {
                    DateTime = x.XDateTime, 
                    InstrumentIsin = isin, 
                    Price = x.YPrice 
                }).ToArray();


            DbContext.InstrumentRanges.Add(newRange);
            DbContext.InstrumentPrices.AddRange(newPricePoints);

            await DbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task<InstrumentDateRange> GetNewRange(string isin, DateRange range, CancellationToken cancellationToken)
        {
            var crossRanges = (await GetCrossRangesAsync(isin, range, cancellationToken));

            var newRange = new InstrumentDateRange() { Isin = isin, From = range.From, To = range.To };

            if (crossRanges.Any())
            {
                var minDateFrom = crossRanges.Min(x => x.From);
                var maxDateTo = crossRanges.Max(x => x.To);


                if (minDateFrom < range.From)
                {
                    newRange.From = minDateFrom;
                }

                InstrumentDateRange LastRange = null;

                if (maxDateTo > range.To)
                {
                    newRange.To = maxDateTo;
                }

                // Удаляем старые диапазоны
                DbContext.RemoveRange(crossRanges);
            }

            return newRange;
        }

        private async Task<InstrumentPrice[]> GetExistedRangePoints(InstrumentDateRange range, CancellationToken cancellationToken)
        {
            var existedPoints = await DbContext.InstrumentPrices.Where(x => 
                x.DateTime.IsBetween(range.From, range.To))
                .ToArrayAsync(cancellationToken);

            return existedPoints;
        }

        private async Task<IEnumerable<InstrumentDateRange>> GetCrossRangesAsync(string isin, DateRange searchRange, CancellationToken cancellationToken)
        {
            var crossRanges = await DbContext.InstrumentRanges.Where(range =>
                range.Isin == isin &&
                (range.From.IsBetween(searchRange) ||
                range.To.IsBetween(searchRange)))
                .ToArrayAsync();

            return crossRanges;
        }

        public async Task<IEnumerable<InvestInstrument>> GetInstrumentsAsync()
        {
            return await DbContext.Instruments.ToArrayAsync();
        }

        public async Task<GetPeriodResponse> GetPeriodAsync(InvestInstrument instrument, DateTime from, DateTime to)
        {
            var existedRanges = await DbContext.InstrumentRanges.Where(r =>
                (r.From <= from && r.To > from) ||
                (r.To >= to && r.From < to))
                .OrderBy(x => x.From)
                .ToArrayAsync();

            var existedPoints = (await DbContext.InstrumentPrices.Where(x =>
                x.InstrumentIsin == instrument.Isin &&
                x.DateTime.IsBetween(from, to))
                .ToArrayAsync())
                .Select(x => 
                    new InvestDataPoint() 
                    { 
                        XDateTime = x.DateTime, 
                        YPrice = x.Price
                    })
                .ToArray();

            if (existedRanges.Length == 0)
            {
                return new GetPeriodResponse()
                {
                    IsCovering = false,
                    MissingRanges = new[]
                    {
                        new DateRange()
                        {
                            From = from,
                            To = to,
                        }
                    },
                    Points = Enumerable.Empty<InvestDataPoint>()
                };
            }
            else if (existedRanges.Length == 1 &&
                    existedRanges.Single() is var existedRange &&
                    existedRange.From == from &&
                    existedRange.To == to)
            {
                return new GetPeriodResponse()
                {
                    IsCovering = true,
                    MissingRanges = Enumerable.Empty<DateRange>(),
                    Points = existedPoints,
                };
            }
            else // > 1 или 1, но не покрывает
            {
                var smallerRange = existedRanges.FirstOrDefault(x => x.From <= from);

                var missingRanges = new List<DateRange>();

                if (smallerRange == null)
                {
                    smallerRange = existedRanges.First();

                    missingRanges.Add(
                        new DateRange() 
                        {
                            From = from,
                            To = smallerRange.From,
                        });
                }

                var currentRange = smallerRange;

                foreach (var range in existedRanges.Skip(1))
                {
                    missingRanges.Add(
                        new DateRange()
                        {
                            From = currentRange.To,
                            To = range.From,
                        });

                    currentRange = range;
                }

                var lastRange = existedRanges.LastOrDefault(x => x.To >= to);

                if (lastRange == null)
                {
                    missingRanges.Add(
                        new DateRange()
                        {
                            From = currentRange.To,
                            To = to,
                        });
                }

                return new GetPeriodResponse()
                {
                    IsCovering = true,
                    MissingRanges = missingRanges,
                    Points = existedPoints,
                };
            }
        }
    }
}
