using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.EntityFramework.Data
{
    public class InstrumentDateRange
    {
        public string Isin { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
    }
}
