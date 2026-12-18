using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class SeatArrangementDetail
    {
        public int Id { get; set; }
        public string EmpDomailId { get; set; }
        public string EmployeeName { get; set; }
        public string BuildingName { get; set; }
        public string FloorName { get; set; }
        public string Wing { get; set; }
        public string Type { get; set; }
        public string AllocatedNumberWS { get; set; }
        public string Vacant { get; set; }
        public string Location { get; set; }
        public string BusinessUnit { get; set; }
        public string Department1 { get; set; }
        public string Department2 { get; set; }
        public bool IsOccupied { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}