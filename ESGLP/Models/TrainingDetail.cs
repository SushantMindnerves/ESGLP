using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class TrainingDetail
    {
        public int Id { get; set; }
        public string TrainingName { get; set; }
        public string TrainingDate { get; set; }
        public int TotalAttendees { get; set; }
        public int CertificateProvided { get; set; }
        public bool IsActive { get; set; }
        public string SUBMITTED_BY { get; set; }
        public string UPDATED_BY { get; set; }
        public DateTime? SUBMITTED_ON { get; set; }
        public DateTime UPDATED_ON { get; set; }
    }
}