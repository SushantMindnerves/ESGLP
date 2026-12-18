using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class DocumentDetails
    {
        public long DocumentId { get; set; }
        public int DomainId { get; set; }
        public string FileName { get; set; }
        public string FileSize { get; set; }
        public string DocTitle { get; set; }
        public string DocType { get; set; }
        public string SubmittedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string SubmittedOnStr { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }

        public string DocumentPath { get; set; }
        public string DocumentURL { get; set; }
    }
}