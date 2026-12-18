using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class UploadFact
    {
        public int Id { get; set; }  
        public string FactTitle { get; set; }
        public string FactDescription { get; set; }

        public string FactCategory { get; set; }  
        public string CategoryName { get; set; }  

        public string SubmittedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public bool IsActive { get; set; } = true;  

    }
}