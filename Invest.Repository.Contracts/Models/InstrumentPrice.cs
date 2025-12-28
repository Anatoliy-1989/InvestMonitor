using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.Contracts.Models
{
    public class InstrumentPrice
    {
        public string InstrumentIsin { get; set; }
        public DateTime DateTime { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"{Price} | {DateTime.ToString("dd.MM.yyyy HH:mm:ss")}";
        }
    }
}
