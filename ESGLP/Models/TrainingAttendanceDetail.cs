using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class TrainingAttendanceDetail
    {
        public int Id { get; set; }
        public int TrainingId { get; set; }
        public string TrainingName { get; set; }
        public int MailSentCount { get; set; }
        public string EmployeeEmail { get; set; }
        public string DomainId { get; set; }
        public string TrainingDate { get; set; }
        public string EmployeeName { get; set; }
        public long? EmployeeCode { get; set; }
        public bool IsActive { get; set; }
        public string SUBMITTED_BY { get; set; }
        public string UPDATED_BY { get; set; }
        public DateTime? SUBMITTED_ON { get; set; }
        public DateTime UPDATED_ON { get; set; }

    }
}