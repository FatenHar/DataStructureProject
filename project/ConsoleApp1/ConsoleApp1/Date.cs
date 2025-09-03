using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Date
    {
        public int day, month, year;
        public Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public int CompareTo(Date num)
        {
            return (year, month, day).CompareTo((num.year, num.month, num.day));

        }
        public override string ToString()
        {
            return $"{day}/{month}/{year}";
        }


    }
}
