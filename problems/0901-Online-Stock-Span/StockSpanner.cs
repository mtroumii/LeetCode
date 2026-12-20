using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0901_Online_Stock_Span
{
    using System.Collections.Generic;

    public class StockSpanner
    {

        List<int> stockPrices;
        public StockSpanner()
        {
            stockPrices = new List<int>();
        }

        public int Next(int price)
        {
            stockPrices.Add(price);
            return _getSpan();
        }

        private int _getSpan()
        {
            int index = stockPrices.Count - 1;
            int ComparedInt = stockPrices[index];
            int MaxConsectutive = 0;

            while (index >= 0 && stockPrices[index] <= ComparedInt)
            {
                MaxConsectutive++;
                index--;
            }
            return MaxConsectutive;
        }
    }
}
