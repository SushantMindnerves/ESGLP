using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class ProjectDataModel
    {
        public string SrNo { get; set; }
        public string State { get; set; }
        public string WTGProjectsLocation { get; set; }
        public string Details { get; set; }
        public string CorpHSEBUHead { get; set; }
        public string CorpHSEBUHeadEmail { get; set; }
        public string StateProjectHead { get; set; }
        public string StateProjectHeadEmail { get; set; }
        public string ProjectManager { get; set; }
        public string ProjectManagerEmail { get; set; }
        public string HSEHead { get; set; }
        public string HSEHeadEmail { get; set; }
        public string SiteHSESPOC { get; set; }
        public string SiteHSESPOCEmail { get; set; }
        public string SiteMaintenanceSPOC { get; set; }
        public string SiteMaintenanceSPOCEmail { get; set; }
        public string SiteStoresSPOC { get; set; }
        public string SiteStoresSPOCEmail { get; set; }
        public string StateAdmin { get; set; }
        public string StateAdminEmail { get; set; }
        public string ProjectsHR { get; set; }
        public string ProjectsHREmail { get; set; }
    }
}