using ESGLP.ActionFilters;
using ESGLP.DAL;
using ESGLP.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Security.AccessControl;
using System.Threading;
using System.Web.Mvc;

namespace SeatingArrangement.Controllers
{
    [SessionActionFilter]
    public class HomeController : Controller
    {

        VideoDal videoDal = new VideoDal();
        public ActionResult Index()  
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            ViewBag.LatestDocuments = videoDal.GetLatestDoc();
            ViewBag.LatestVideos = videoDal.GetLatestVideo();
            ViewBag.TranningMaxDate = videoDal.GetTranningMaxDate(0);
            ViewBag.PoliceMaxDate = videoDal.GetDocumentMaxDate(1);
            ViewBag.RegulatoryUpdatesMaxDate = videoDal.GetDocumentMaxDate(3);
            ViewBag.EresourcesMaxDate = videoDal.GetDocumentMaxDate(4);
            ViewBag.NotificationsMaxDate = videoDal.GetDocumentMaxDate(6);
            ViewBag.FactMaxDate = videoDal.GetFactMaxDate(1);
            ViewBag.DidYouKnowMaxDate = videoDal.GetFactMaxDate(2);

            ViewBag.AcrossSuzlonGroupMaxDate = videoDal.GetAcrossSuzlonGroupMaxDate(0);
            ViewBag.RewardsRecognitionsMaxDate = videoDal.GetRewardsRecognitionsMaxDate();
            ViewBag.AchiversMaxDate = videoDal.GetAchiversMaxDate(0);
            ViewBag.BadgeHoldersMaxDate = videoDal.GetBadgeHoldersMaxDate(0);
            ViewBag.ProductSustainabilityMaxDate = videoDal.GetProductSustainabilityMaxDate();
            ViewBag.SupplierSustainabilityMaxDate = videoDal.GetSupplierSustainabilityMaxDate();
            ViewBag.ActionPlanMaxDate = videoDal.GetActionPlanMaxDate();
            ViewBag.SurveyAssessmentsMaxDate = videoDal.GetSurveyAssessmentsMaxDate(); 
            ViewBag.BusinessUnitMaxDateMaxDate = videoDal.GetBusinessUnitMaxDate(0);

            return View();
        }

        public ActionResult TrainingCalendar()
        {
            ViewBag.TranningMaxDate = videoDal.GetTranningMaxDate(0);
            ViewBag.AttendancePageMaxDate = videoDal.GetDocumentMaxDate(2);
            ViewBag.TranningMaxDate3 = videoDal.GetTranningMaxDate(3);
            ViewBag.TranningMaxDate4 = videoDal.GetTranningMaxDate(4);
            ViewBag.TranningMaxDate5 = videoDal.GetTranningMaxDate(5);

            return View();
        }

        public ActionResult WorkShopCategories()
        {
            return View();
        }
        public ActionResult WorkShopEnvironment()
        {
           
            ViewBag.Type2Video = videoDal.GetAllVideosByCategory("Environment");

            return View();
        }
        public ActionResult WorkShopSocial()
        {
           
            ViewBag.Type2Video = videoDal.GetAllVideosByCategory("Social");

            return View();
        }
        public ActionResult WorkShopGovernance()
        {
           
            ViewBag.Type2Video = videoDal.GetAllVideosByCategory("Governance");

            return View();
        }
        public ActionResult TrainingForPreparer()
        {
           
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Training for Preparer");

            return View();
        }
        public ActionResult TrainingForReviewerAndApprover()
        {
           
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Training for Reviewer and Approver");

            return View();
        }
        public ActionResult TrainingForAll()
        {
           
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Training for all");

            return View();
        } 
        public ActionResult TrainingCategories()
        {
            return View();
        }
        public ActionResult WorkInProgress()
        {
            return View();
        }

        public ActionResult RecordedSessions()
        {
            ViewBag.workshopTranningMaxDate = videoDal.GetTranningMaxDate(1);
            ViewBag.PlatformTranningMaxDate = videoDal.GetTranningMaxDate(2);

            return View();
        }

        public ActionResult TrainingVideo()
        {
           
            //ViewBag.Type1Video = videoDal.GetVideosESGL(1);
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("ESG Platform Training`s");

            return View();
        }

        public ActionResult Podcast()
        {
           
            ViewBag.TranningMaxDate3 = videoDal.GetTranningMaxDate(3);

            //ViewBag.Type1Video = videoDal.GetVideosESGL(1);
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Podcast");

            return View();

        }
        
        public ActionResult CoffeeSessionWebinars()
        {
           
            ViewBag.TranningMaxDate4 = videoDal.GetTranningMaxDate(4);

            //ViewBag.Type1Video = videoDal.GetVideosESGL(1);
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Coffee Session Webinars");

            return View();
        }

        public ActionResult SustainabilitySyncMeet()
        {

           
            ViewBag.TranningMaxDate5 = videoDal.GetTranningMaxDate(5);

            //ViewBag.Type1Video = videoDal.GetVideosESGL(1);
            ViewBag.Type1Video = videoDal.GetAllVideosByCategory("Sustainability Sync Meet");

            return View();
        }

        public ActionResult WorkShopVideo()
        {
           
            //ViewBag.Type2Video = videoDal.GetVideosESGL(2);
            ViewBag.Type2Video = videoDal.GetAllVideosByCategory("Workshop");
            return View();
        }

        public ActionResult Workspace()
        {
            return View();
        }

        public ActionResult Policies()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type1Doc = videoDal.GetAllDocumentsByCategory("Policies");



            return View();
        }
        public ActionResult Achivers()
        {
            ViewBag.AchiversMaxDate1 = videoDal.GetAchiversMaxDate(1);
            ViewBag.AchiversMaxDate2 = videoDal.GetAchiversMaxDate(2);
            ViewBag.AchiversMaxDate3 = videoDal.GetAchiversMaxDate(3);
            ViewBag.AchiversMaxDate4 = DateTime.Now.ToString("yyyy-MM-dd");

            return View();
        }

        public ActionResult BadgeHolders()
        {
            ViewBag.BadgeHoldersMaxDate1 = videoDal.GetBadgeHoldersMaxDate(1);
            ViewBag.BadgeHoldersMaxDate2 = videoDal.GetBadgeHoldersMaxDate(2);
            ViewBag.BadgeHoldersMaxDate3 = videoDal.GetBadgeHoldersMaxDate(3);
            ViewBag.BadgeHoldersMaxDate4 = videoDal.GetBadgeHoldersMaxDate(4);
            ViewBag.BadgeHoldersMaxDate5 = videoDal.GetBadgeHoldersMaxDate(5);
            ViewBag.BadgeHoldersMaxDate6 = videoDal.GetBadgeHoldersMaxDate(6);
            ViewBag.BadgeHoldersMaxDate7 = videoDal.GetBadgeHoldersMaxDate(7);

            return View();
        }

        public ActionResult BU()
        {
            ViewBag.BusinessUnitMaxDate1 = videoDal.GetBusinessUnitMaxDate(1);
            ViewBag.BusinessUnitMaxDate2= videoDal.GetBusinessUnitMaxDate(2);
            ViewBag.BusinessUnitMaxDate3 = videoDal.GetBusinessUnitMaxDate(3);
            ViewBag.BusinessUnitMaxDate4 = videoDal.GetBusinessUnitMaxDate(4);

            return View();
        }
        public ActionResult Manufacturing()
        {
            ViewBag.BusinessUnitMaxDateForInsideTabs1 = videoDal.GetBusinessUnitMaxDateForInsideTabs(1);
            ViewBag.BusinessUnitMaxDateForInsideTabs2 = videoDal.GetBusinessUnitMaxDateForInsideTabs(2);
            ViewBag.BusinessUnitMaxDateForInsideTabs3 = videoDal.GetBusinessUnitMaxDateForInsideTabs(3);
            ViewBag.BusinessUnitMaxDateForInsideTabs4 = videoDal.GetBusinessUnitMaxDateForInsideTabs(4);
           

            return View();
        }
        public ActionResult Projects()
        {
            ViewBag.BusinessUnitMaxDateForInsideTabs5 = videoDal.GetBusinessUnitMaxDateForInsideTabs(5);
            ViewBag.BusinessUnitMaxDateForInsideTabs6 = videoDal.GetBusinessUnitMaxDateForInsideTabs(6);
            ViewBag.BusinessUnitMaxDateForInsideTabs7 = videoDal.GetBusinessUnitMaxDateForInsideTabs(7);
            ViewBag.BusinessUnitMaxDateForInsideTabs8 = videoDal.GetBusinessUnitMaxDateForInsideTabs(8);
            return View();
        }
        public ActionResult OMSBusiness()
        {
            ViewBag.BusinessUnitMaxDateForInsideTabs9 = videoDal.GetBusinessUnitMaxDateForInsideTabs(9);
            ViewBag.BusinessUnitMaxDateForInsideTabs10 = videoDal.GetBusinessUnitMaxDateForInsideTabs(10);
            ViewBag.BusinessUnitMaxDateForInsideTabs11 = videoDal.GetBusinessUnitMaxDateForInsideTabs(11);
            ViewBag.BusinessUnitMaxDateForInsideTabs12 = videoDal.GetBusinessUnitMaxDateForInsideTabs(12);
            return View();
        }
        public ActionResult SEForge()
        {
            ViewBag.BusinessUnitMaxDateForInsideTabs13 = videoDal.GetBusinessUnitMaxDateForInsideTabs(13);
            ViewBag.BusinessUnitMaxDateForInsideTabs14= videoDal.GetBusinessUnitMaxDateForInsideTabs(14);
            ViewBag.BusinessUnitMaxDateForInsideTabs15 = videoDal.GetBusinessUnitMaxDateForInsideTabs(15);
            ViewBag.BusinessUnitMaxDateForInsideTabs16 = videoDal.GetBusinessUnitMaxDateForInsideTabs(16);
            return View();
        }

        public ActionResult HeadSustainability()
        {
            return View();
        }

        public ActionResult RegulatoryUpdates()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Regulatory Updates");
            return View();
        }


        public ActionResult ProxyPdf(string url)
        {

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0");
                    byte[] data = client.DownloadData(url);
                    return File(data, "application/pdf");
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error fetching PDF: " + ex.Message);
            }

        }


        public ActionResult RewardsRecognitions()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Rewards & Recognitions");
            return View();
        }

        public ActionResult SuccessStories()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];

            ViewBag.Champions = videoDal.GetAchiverDetails(3);
            return View();
        }
        public ActionResult SustainabilityChampions()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Champions = videoDal.GetAchiverDetails(2);
            return View();
        }

        public ActionResult SustainabilityWarriors()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];

            ViewBag.Champions = videoDal.GetAchiverDetails(1);
            return View();
        }
        public ActionResult SustainabilityExcellenceAward()
        {
            ViewBag.Champions = videoDal.GetAchiverDetails(4);
            return View();            
        }
        public ActionResult ProductSustainability()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Product Sustainability");
            return View();
        }

        public ActionResult SupplierSustainability()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Supplier Sustainability");
            return View();
        }
        public ActionResult SurveyAssessments()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type4Doc = videoDal.GetAllDocumentsByCategory("Survey Assessments");
            return View();
        }

        public ActionResult ActionPlan()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Action Plan");
            return View();
        }

        public ActionResult SEMA()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("SEMA");
            return View();
        }

        public ActionResult GoalsCommitments()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Goals & Commitments");
            return View();
        }

        public ActionResult Framework()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Framework");
            return View();
        }
           
        public ActionResult TrainingMaterials()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Training Materials");
            return View();
        }

        public ActionResult NominationforSustainabilityWarriors()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Nomination for Sustainability Warriors");
            return View();
        }  
        public ActionResult SustainabilityWarrioroftheMonth()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Sustainability Warrior of the Month");
            return View();
        }
        public ActionResult SustainabilityChampionoftheMonth()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Sustainability Champion of the Month");
            return View();
        }
        public ActionResult ResGenExcellenceinManufacturingPlants()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ResGen Excellence in Manufacturing Plants");
            return View();
        }
        public ActionResult ResGenExcellenceatProjects()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ResGen Excellence at Projects");
            return View();
        }
        public ActionResult ResGenExcellenceinOMS()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ResGen Excellence in OMS");
            return View();
        }

        public ActionResult ResGenExcellenceatSEForge()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ResGen Excellence at SE Forge");
            return View();
        }

        //public ActionResult Roadmap()
        //{
        //    var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
        //   
        //    ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Roadmap");
        //    return View();
        //}

        //public ActionResult Performance()
        //{
        //    var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
        //   
        //    ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Performance");
        //    return View();
        //}

        //public ActionResult ESGPlatform()
        //{
        //    var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
        //   
        //    ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ESG Platform");
        //    return View();
        //}
        public ActionResult AcrossGroup()
        {
            ViewBag.AcrossSuzlonGroupMaxDate1 = videoDal.GetAcrossSuzlonGroupMaxDate(1);
            ViewBag.AcrossSuzlonGroupMaxDate2 = videoDal.GetAcrossSuzlonGroupMaxDate(2);
            ViewBag.AcrossSuzlonGroupMaxDate3 = videoDal.GetAcrossSuzlonGroupMaxDate(3);
            return View();
        }
        public ActionResult KPIManufacturing()
        {
           
            ViewBag.PlantData = videoDal.GetManufacturingData();
            return View();
        }
        public ActionResult KPIOMSBusiness()
        {
           
            ViewBag.OMSData = videoDal.GetOMSData();
            return View();
        }
        public ActionResult KPIProjects()
        {
           
            ViewBag.ProjectSPOCData = videoDal.GetProjectData();
            return View();
        }
        public ActionResult KPISEForge()
        {
           
            ViewBag.SEforgeData = videoDal.GetSeforgeData();
            return View();
        } 
        
        public ActionResult RoadmapManufacturing()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Roadmap Manufacturing");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }
        public ActionResult PerformanceManufacturing()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Performance Manufacturing");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        } 
        
        public ActionResult SPOCSustainabilityPlantLevelManufacturing()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("SPOC Sustainability PlantLevel Manufacturing");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        } 
        
        public ActionResult ESGPlatformManufacturing()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ESG Platform Manufacturing");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }
        //

        public ActionResult RoadmapProjects()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Roadmap Projects");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }
        public ActionResult PerformanceProjects()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Performance Projects");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult SPOCSustainabilitySiteLevelProjects()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("SPOC Sustainability PlantLevel Projects");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult ESGPlatformProjects()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ESG Platform Projects");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult RoadmapOMSBusiness()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Roadmap OMSBusiness");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult PerformanceOMSBusiness()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Performance OMSBusiness");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult SPOCSustainabilitySiteLevelOMSBusiness()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("SPOC Sustainability PlantLevel OMSBusiness");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult ESGPlatformOMSBusiness()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ESG Platform OMSBusiness");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult RoadmapSEForge()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Roadmap SE Forge");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }
        public ActionResult PerformanceSEForge()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("Performance SE Forge");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult SPOCSustainabilitySiteLevelSEForge()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("SPOC Sustainability PlantLevel SE Forge");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }

        public ActionResult ESGPlatformSEForge()
        {
           
            ViewBag.Type3Doc = videoDal.GetAllDocumentsByCategory("ESG Platform SE Forge");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];
            return View();
        }


        //

        public ActionResult DidYouKnow()
        {
           
            ViewBag.Type2fact = videoDal.GetFactsByCategory(2);
            return View();
        }

        public ActionResult Facts()
        {
           
            ViewBag.Type1fact = videoDal.GetFactsByCategory(1);

            return View();
        }

        public ActionResult FlashScreen()
        {
            return View();
        }

        public ActionResult EResource()
        {
           
            ViewBag.Type4Doc = videoDal.GetAllDocumentsByCategory("E-resources");

            ViewBag.DocumentBaseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];

            return View();
        }

        public ActionResult Notifications()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type6Doc = videoDal.GetAllDocumentsByCategory("Notifications");
            return View();
        }

        public ActionResult AttendancePage()
        {
            var documentUploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
           
            ViewBag.Type2Doc = videoDal.GetAllDocumentsByCategory("AttendancePage");
            return View();
        }

    }
}