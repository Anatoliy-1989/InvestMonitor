using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Strategies.Models
{
    public class TradeParameters
    {
        public double DownPercent { get; set; }
        public int DownDistanceSeconds { get; set; }

        public double UpPercent { get; set; } = 0.1D;
        public int AllowedWaitTimeSeconds { get; set; }
    }
}
