using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class VideoUpload
    {
        public long Id { get; set; }
        public int DomainId { get; set; }
        public string FileName { get; set; }
        public string FileSize { get; set; }
        public string VideoTitle { get; set; }
        public string VideoType { get; set; }
        public string SubmittedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
        public string VideoURL { get; set; }
        public string VideoPath { get; set; }

        public DateTime UPDATED_ON { get; set; }

        public string Name { get; set; }



    }
}