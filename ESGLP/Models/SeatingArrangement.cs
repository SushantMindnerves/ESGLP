using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class SeatingArrangement
    {
        public int Building { get; set; }
        public int Floor { get; set; }
        public int Wing { get; set; }
        public HttpPostedFileBase File { get; set; }
    }
}