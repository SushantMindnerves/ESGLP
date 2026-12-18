using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class Achivers
    {
        public int id { get; set; }
        public string Achiver { get; set; }
        public string TextLine1 { get; set; }
        public string TextLine2 { get; set; }
        public int AchiverCatergory { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
        public string CreatedOn { get; set; }
    }
}