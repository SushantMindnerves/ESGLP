using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class SeatingModel
    {
        public int SeatNumber { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Type { get; set; }
        public string Wing { get; set; }
        public bool IsOccupied { get; set; }
     
    }
}