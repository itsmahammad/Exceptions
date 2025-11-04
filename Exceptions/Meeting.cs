using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class Meeting
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Fullname { get; set; }

        public Meeting(string fullname, DateTime fromDate, DateTime toDate)
        {
            FromDate = fromDate;
            ToDate = toDate;
            Fullname = fullname;
        }
    }
}
