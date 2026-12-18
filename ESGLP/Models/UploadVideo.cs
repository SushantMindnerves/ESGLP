using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class UploadVideo
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long FileSize { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string SubmittedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime SubmittedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime UPDATED_ON { get; set; }
        public int DomainId { get; set; }
    }
}