using ESGLP.ActionFilters;
using ESGLP.DAL;
using ESGLP.Models;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.AccessControl;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using SelectPdf;
using System.Web.Helpers;
using ClosedXML.Excel;
using System.Diagnostics;

namespace ESGLP.Controllers
{
    [SessionActionFilter]
    public class AdminController : Controller
    {
        VideoDal VideoCategory = new VideoDal();

        public ActionResult Index()
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        public ActionResult SlamBook(string fileName = "")
        {
           ViewBag.FileName= fileName;   
            return View();
        } 

       
        public ActionResult Inauguration()
        {
          
            return View();

        }
        public ActionResult FlashScreenSlamBook()
        {
            
            return View();

        }

        public ActionResult PDFAdminView()
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            return View();

        }

        public ActionResult UploadDocument()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.DocumentCategory = VideoCategory.GetDocumentCategories();
            ViewBag.getDocUpload = VideoCategory.GetAllDocumentDetails();
            return View();
        }


        public ActionResult UploadDocumentSlamBook()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.getDocUpload = VideoCategory.GetAllDocumentDetailsSlamBook();
            return View();
        }



        public ActionResult UploadDocumentPDFDashboard()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.DocumentCategory = VideoCategory.GetDocumentCategories();
            ViewBag.getDocUpload = VideoCategory.GetAllDocumentDetails();
            return View();
        }

        public JsonResult GetallDoc()
        {
            var activeDoc = VideoCategory.GetAllDocumentDetails();

            return Json(activeDoc, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadDocumentsListExcel()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                var activeDoc = VideoCategory.GetAllDocumentDetails();
                Debug.WriteLine("documents list data: " + JsonConvert.SerializeObject(activeDoc));

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Documents");

                    // Header
                    string[] headers = { "FileName", "FileSize", "DocTitle", "DocType", "Created Date" };
                    for (int i = 0; i < headers.Length; i++)
                        ws.Cell(1, i + 1).Value = headers[i];

                    // Data
                    int row = 2;
                    foreach (var r in activeDoc)
                    {
                        ws.Cell(row, 1).Value = r.FileName ?? "";
                        ws.Cell(row, 2).Value = r.FileSize ?? "";
                        ws.Cell(row, 3).Value = r.DocTitle ?? "";
                        ws.Cell(row, 4).Value = r.DocType ?? "";
                        ws.Cell(row, 5).Value = r.SubmittedOnStr ?? "";
                        row++;
                    }

                    // Style header
                    ws.Range(1, 1, 1, headers.Length).Style.Font.Bold = true;
                    ws.Columns().AdjustToContents();

                    using (var ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);
                        return File(ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "document_list.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetallDocSlamBook()
        {
            var activeDoc = VideoCategory.GetAllDocumentDetailsSlamBook();

            return Json(activeDoc, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UploadVideo()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            ViewBag.VideoCategory = VideoCategory.GetVideoCategories();
            ViewBag.getVideoUpload = VideoCategory.GetAllVideoDetails();

            return View();
        }
        public JsonResult GetallVideo()
        {
            var activeVideos = VideoCategory.GetAllVideoDetails();

            ViewBag.Type1Video = VideoCategory.GetAllVideoDetails();

            return Json(activeVideos, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult UploadDocuments(HttpPostedFileBase[] Documentfile, string tableData)
        {
            try
            {
                UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

                ClsResponse clsResponse = new ClsResponse();


                string updatedBy = objloginModel.DomainID;
                string submittedBy = objloginModel.DomainID;
                string uploadPath = ConfigurationManager.AppSettings["DocumentUploadPath"];
                string baseUrl = ConfigurationManager.AppSettings["DocumentBaseUrl"];

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                if (Documentfile != null && Documentfile.Length > 0)
                {
                    foreach (var file in Documentfile)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string filePath = Path.Combine(uploadPath, file.FileName);

                            file.SaveAs(filePath);
                        }
                    }
                }

                List<DocumentDetails> tableDataList = new List<DocumentDetails>();
                if (!string.IsNullOrEmpty(tableData))
                {
                    tableDataList = JsonConvert.DeserializeObject<List<DocumentDetails>>(tableData);
                }

                var documentDal = new VideoDal();

                foreach (var row in tableDataList)
                {
                    if (Documentfile != null && Documentfile.Length > 0)
                    {
                        var uploadedFile = Documentfile.FirstOrDefault(f => f.FileName == row.FileName);
                        if (uploadedFile != null)
                        {
                            row.FileSize = (uploadedFile.ContentLength / 1024).ToString() + " KB";

                            row.DocumentPath = Path.Combine(uploadPath, uploadedFile.FileName);
                            //row.DocumentURL = $"{baseUrl}/UploadedDocuments/{uploadedFile.FileName}";
                            row.DocumentURL = $"{baseUrl}/{uploadedFile.FileName}";
                        }
                    }
                    row.UpdatedBy = updatedBy;
                    row.SubmittedBy = submittedBy;
                    long result = documentDal.InsertDocumentDetails(row);

                    if (result <= 0)
                    {
                        return Json(new { success = false, message = "Error while saving document details for: " + row.DocTitle });
                    }
                }

                return Json(new { success = true, message = "Files and table data submitted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        public ActionResult UploadDocumentsSlamBook(HttpPostedFileBase[] Documentfile, string tableData)
        {
            try
            {
                UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

                ClsResponse clsResponse = new ClsResponse();


                string updatedBy = objloginModel.DomainID;
                string submittedBy = objloginModel.DomainID;
                string uploadPath = ConfigurationManager.AppSettings["documentuploadpathSlamBook"];
                string baseUrl = ConfigurationManager.AppSettings["documentbaseurlSlamBook"];

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                if (Documentfile != null && Documentfile.Length > 0)
                {
                    foreach (var file in Documentfile)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string filePath = Path.Combine(uploadPath, file.FileName);

                            file.SaveAs(filePath);
                        }
                    }
                }

                List<DocumentDetails> tableDataList = new List<DocumentDetails>();
                if (!string.IsNullOrEmpty(tableData))
                {
                    tableDataList = JsonConvert.DeserializeObject<List<DocumentDetails>>(tableData);
                }

                var documentDal = new VideoDal();

                foreach (var row in tableDataList)
                {
                    if (Documentfile != null && Documentfile.Length > 0)
                    {
                        var uploadedFile = Documentfile.FirstOrDefault(f => f.FileName == row.FileName);
                        if (uploadedFile != null)
                        {
                            row.FileSize = (uploadedFile.ContentLength / 1024).ToString() + " KB";

                            row.DocumentPath = Path.Combine(uploadPath, uploadedFile.FileName);
                            //row.DocumentURL = $"{baseUrl}/UploadedDocuments/{uploadedFile.FileName}";
                            row.DocumentURL = $"{baseUrl}/{uploadedFile.FileName}";
                        }
                    }
                    row.UpdatedBy = updatedBy;
                    row.SubmittedBy = submittedBy;
                    long result = documentDal.InsertDocumentDetailsSlamBook(row);

                    if (result <= 0)
                    {
                        return Json(new { success = false, message = "Error while saving document details for: " + row.DocTitle });
                    }
                }

                return Json(new { success = true, message = "Files and table data submitted successfully!" });

                // return RedirectToAction("UploadDocumentSlamBook", "Admin");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }




        [HttpPost]
        public ActionResult UploadVideoDetails(HttpPostedFileBase[] Videofile, string tableData)
        {
            try
            {
                UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

                ClsResponse clsResponse = new ClsResponse();


                string updatedBy = objloginModel.DomainID;
                string submittedBy = objloginModel.DomainID;

                string uploadPath = ConfigurationManager.AppSettings["VideoUploadPath"];
                string baseUrl = ConfigurationManager.AppSettings["VideoBaseUrl"];

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                if (Videofile != null && Videofile.Length > 0)
                {
                    foreach (var file in Videofile)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string filePath = Path.Combine(uploadPath, file.FileName);

                            file.SaveAs(filePath);
                        }
                    }
                }
                List<VideoUpload> tableDataList = new List<VideoUpload>();
                if (!string.IsNullOrEmpty(tableData))
                {
                    tableDataList = JsonConvert.DeserializeObject<List<VideoUpload>>(tableData);
                }

                var videoDal = new VideoDal();

                foreach (var row in tableDataList)
                {
                    if (Videofile != null && Videofile.Length > 0)
                    {
                        var uploadedFile = Videofile.FirstOrDefault(f => f.FileName == row.FileName);
                        if (uploadedFile != null)
                        {
                            row.FileSize = (uploadedFile.ContentLength / 1024).ToString() + " KB";

                            row.VideoPath = Path.Combine(uploadPath, uploadedFile.FileName);
                            row.VideoURL = $"{baseUrl}{uploadedFile.FileName}";
                        }
                    }

                    row.UpdatedBy = updatedBy;
                    row.SubmittedBy = submittedBy;
                    long result = videoDal.InsertVideoDetails(row);

                    if (result <= 0)
                    {
                        return Json(new { success = false, message = "Error while saving video details for: " + row.VideoTitle });
                    }
                }

                return Json(new { success = true, message = "Files and table data submitted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public ActionResult UpdateVideoDetails(int Id, string VideoTitle, string VideoType)
        {
            try
            {
                UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
                if (objloginModel == null)
                {
                    return Json(new { success = false, message = "Session Expired!"  });
                }


                VideoUpload videoUpload = new VideoUpload();
                videoUpload.Id = Id;
                videoUpload.VideoTitle = VideoTitle;    
                videoUpload.VideoType = VideoType;

                long result = new VideoDal().UpdateVideoDetails(videoUpload,objloginModel.DomainID);

                if (result <= 0)
                {
                    return Json(new { success = false, message = "Error while updating video details for: " + VideoTitle });
                }

                return Json(new { success = true, message = "Data updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        public JsonResult DeleteVideoMasterDetails(int Id)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (Id <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.DeleteVideoDetails(Id);
                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File Deactivate successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error deleting file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        [HttpPost]
        public JsonResult DeleteDocumnetMasterDetails(int DocumentId)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (DocumentId <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.DeleteDocumentDetails(DocumentId);
                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File deactive successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error deleting file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }


        [HttpPost]
        public JsonResult DeleteDocumnetMasterDetailsSlamBook(int DocumentId)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (DocumentId <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.DeleteDocumnetMasterDetailsSlamBook(DocumentId);
                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File deactive successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error deleting file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public ActionResult GetDeactiveVideo()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllDeactiveVideo();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetDeactiveDocumnet()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllDeactiveDocuments();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetAllDeactiveDocumentsSlamBook()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllDeactiveDocumentsSlamBook();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetSavedVideos()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllVideoDetails();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult RevertVideo(int Id)
        {
            ClsResponse clsResponse = new ClsResponse();
            if (Id <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.RevertVideoDetails(Id);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File reverted successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given file name.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error reverting the file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }


        [HttpPost]
        public JsonResult RevertDocument(int DocumentId)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (DocumentId <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.RevertDocumentDetails(DocumentId);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File reverted successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given document ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error reverting the file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }


        [HttpPost]
        public JsonResult RevertDocumentSlamBook(int DocumentId)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (DocumentId <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.RevertDocumentDetailsSlamBook(DocumentId);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File reverted successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given document ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error reverting the file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }



        public ActionResult Uploadfact()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.factCategory = VideoCategory.GetFactCategories();

            return View();
        }

        public ActionResult Training()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }


            return View();
        }

        [HttpPost]
        public JsonResult UploadFactDetails(UploadFact factModel)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (string.IsNullOrWhiteSpace(factModel.FactTitle) || string.IsNullOrWhiteSpace(factModel.FactDescription))
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Fact title and description cannot be empty.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.InsertFactDetails(factModel);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Fact uploaded successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to upload fact.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while uploading fact.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }
        public ActionResult getfactUpload()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllFactDetails();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public JsonResult DeactiveFact(int Id)
        {
            ClsResponse clsResponse = new ClsResponse();

            if (Id <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.DeactiveFact(Id);
                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Fact deactivated successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No fact found with the given ID.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error deactivating fact.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public ActionResult GetDeactivefact()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();

                var data = videoDal.GetAllDeactiveFact();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult RevertFact(int Id)
        {
            ClsResponse clsResponse = new ClsResponse();
            if (Id <= 0)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Invalid ID provided.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.RevertfactDetails(Id);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "File reverted successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "No file found with the given file name.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error reverting the file.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        [HttpPost]
        public JsonResult UpdateFactDetails(UploadFact factModel)
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];

            factModel.UpdatedBy = objloginModel.DomainID;
            factModel.SubmittedBy = objloginModel.DomainID;
            ClsResponse clsResponse = new ClsResponse();

            if (string.IsNullOrWhiteSpace(factModel.FactTitle) || string.IsNullOrWhiteSpace(factModel.FactDescription))
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Fact title and description cannot be empty.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            try
            {
                long result = VideoCategory.UpdateFactDetails(factModel);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Fact uploaded successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to upload fact.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while uploading fact.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        [HttpPost]
        public JsonResult UpdateSlamBookDetails(long DocumentId, string DocTitle)
        {
            // Session check
            UserInfo objloginModel = null;
            if (HttpContext.Session != null && HttpContext.Session["__userDetails"] != null)
            {
                objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            }
            else
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            ClsResponse clsResponse = new ClsResponse();

            if (string.IsNullOrWhiteSpace(DocTitle))
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Document title cannot be empty.";
                return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
            }

            DocumentDetails documentDetails = new DocumentDetails
            {
                DocumentId = DocumentId,
                DocTitle = DocTitle,
                UpdatedBy = objloginModel.DomainID
            };

            try
            {
                long result = VideoCategory.UpdateSlamDetails(documentDetails);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Document Details updated successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to update Document Details.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while updating Document Details.";
                // Log ex.Message as needed
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }


        [HttpPost]
        public ActionResult SaveTraining(TrainingDetail model)
        {
            ClsResponse clsResponse = new ClsResponse();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            try
            {
                model.SUBMITTED_BY = _UserInfo.DomainID;
                model.UPDATED_BY = _UserInfo.DomainID;
                model.SUBMITTED_ON = DateTime.Now;
                model.UPDATED_ON = DateTime.Now;
                long result = VideoCategory.InsertTrainingDetails(model);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Training Details Saved successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to Saved Training Details .";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while Saveing Training.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public ActionResult GetTrainingDetails()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();
                var data = videoDal.GetTrainingDetails();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult UpdateTraining(TrainingDetail model)
        {
            ClsResponse clsResponse = new ClsResponse();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            try
            {
                model.UPDATED_BY = _UserInfo.DomainID;
                model.UPDATED_ON = DateTime.Now;

                // This function should update the record and return affected rows or success flag
                long result = VideoCategory.UpdateTrainingDetails(model); // returns true if update successful

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Training Details updated successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to update Training Details.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while updating Training.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        [HttpPost]
        public ActionResult DeleteTraining(TrainingDetail model)
        {
            ClsResponse clsResponse = new ClsResponse();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            try
            {
                // Only update IsActive, UpdatedBy, UpdatedOn
                model.UPDATED_BY = _UserInfo.DomainID;
                model.UPDATED_ON = DateTime.Now;

                long result = VideoCategory.DeactivateTraining(model.Id, model.UPDATED_BY, model.UPDATED_ON);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Training deleted (deactivated) successfully.";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to delete (deactivate) Training.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred while deleting Training.";
                Console.WriteLine("Error: " + ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public ActionResult Training_AttendanceDetails(int id)
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            TrainingAttendanceDetail trainingAttendanceDetail = new TrainingAttendanceDetail();
            TrainingDetail trainingDetail = new TrainingDetail();

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();
                trainingDetail = videoDal.GetTrainingDetailsById(id);
                trainingAttendanceDetail.TrainingName = trainingDetail.TrainingName;
                trainingAttendanceDetail.TrainingId = trainingDetail.Id;
                return View(trainingAttendanceDetail);
            }
            catch (Exception ex)
            {
                return View();
            }

        }



        public ActionResult ResoponseSubmittedView()
        {

            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();


        }

        public ActionResult GetReportingManagerDetails(string EmployeeName)
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            SAPDAL sAPDAL = new SAPDAL();
            if (objloginModel != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    //List<UserInfo> userAttributesList = new List<UserInfo>();
                    //var result = mailcs.GetAdSearchList(EmployeeName);

                    var result = sAPDAL.GetReportingManagerDetails(EmployeeName);


                    string JSONString = string.Empty;

                    if (result != null)
                        JSONString = JsonConvert.SerializeObject(result);

                    //if (result != null)
                    // JSONString = JsonConvert.SerializeObject(result);

                    _Rsp.sData = JSONString;
                    _Rsp.IsSuccess = true;
                    _Rsp.Msg = "success";

                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    _Rsp.sData = null;
                    _Rsp.IsSuccess = false;
                    _Rsp.Msg = ex.Message.ToString();
                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
            }

            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        [HttpPost]
        public ActionResult SaveAttendanceDetails(TrainingAttendanceDetail model)
        {
            ClsResponse clsResponse = new ClsResponse();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            try
            {
                model.SUBMITTED_BY = _UserInfo.DomainID;
                model.UPDATED_BY = _UserInfo.DomainID;
                model.SUBMITTED_ON = DateTime.Now;
                model.UPDATED_ON = DateTime.Now;
                VideoDal videoDal = new VideoDal();

                long result = videoDal.SaveAttendanceDetails(model);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Attendance details saved!";
                }
                else
                {
                    clsResponse.IsSuccess = false;
                    clsResponse.Msg = "Failed to save attendance details.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsSuccess = false;
                clsResponse.Msg = "Error occurred: " + ex.Message;
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public ActionResult GetAttendanceList(int id)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();
                var data = videoDal.GetAttendanceList(id);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }

       
        public ActionResult DownloadAttendanceListExcel(int id)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();
                var data = videoDal.GetAttendanceList(id);
                Debug.WriteLine("attendance list data: " + JsonConvert.SerializeObject(data));

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Attendance");

                    // Header
                    string[] headers = { "TrainingName", "TrainingDate", "EmployeeName", "EmployeeCode" };
                    for (int i = 0; i < headers.Length; i++)
                        ws.Cell(1, i + 1).Value = headers[i];

                    // Data
                    int row = 2;
                    foreach (var r in data)
                    {
                        ws.Cell(row, 1).Value = r.TrainingName ?? "";
                        ws.Cell(row, 2).Value = r.TrainingDate ?? "";
                        ws.Cell(row, 3).Value = r.EmployeeName ?? "";
                        ws.Cell(row, 4).Value = r.EmployeeCode;
                        row++;
                    }

                    // Style header
                    ws.Range(1, 1, 1, headers.Length).Style.Font.Bold = true;
                    ws.Columns().AdjustToContents();

                    using (var ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);      
                        return File(ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "attendance_list.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the data." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult CertificateView(long empCode, int trainingId,string email)
        {
            UserInfo objloginModel = (UserInfo)HttpContext.Session["__userDetails"];
            TrainingAttendanceDetail trainingAttendanceDetail = new TrainingAttendanceDetail();
            TrainingDetail trainingDetail = new TrainingDetail();

            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                VideoDal videoDal = new VideoDal();
                trainingAttendanceDetail = videoDal.GetAttendanceDetailsById(empCode, trainingId,email);
                return View(trainingAttendanceDetail);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Training");
            }
        }

        [HttpPost]
        public JsonResult SendCertificateMail(long empCode, int trainingId, string email)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__userDetails"];

            try
            {
                // Get attendance details
                VideoDal videoDal = new VideoDal();
                Mail mail = new Mail();
                var trainingAttendanceDetail = videoDal.GetAttendanceDetailsById(empCode, trainingId,email);

                // Render certificate view to HTML string
                string certificateHtml = RenderRazorViewToString("CertificateViewforMail", trainingAttendanceDetail);

                // Convert HTML to PDF (for attachment)
                byte[] pdfBytes = HtmlToPdf(certificateHtml);

                // Prepare Mail
                string toEmail = trainingAttendanceDetail.EmployeeEmail; // Use real attendee email
                string subject = "Your Training Certificate";
                //     string body = $@"
                //    <p>Dear {trainingAttendanceDetail.EmployeeName},</p>
                //    <p>Congratulations! You have successfully completed the training <b>{trainingAttendanceDetail.TrainingName}</b> on <b>{trainingAttendanceDetail.TrainingDate:dd-MMM-yyyy}</b>.</p>
                //    <p>Your certificate is attached to this email, and also displayed below for your reference:</p>
                //    <br><br>
                //    {certificateHtml}
                //    <br><br>
                //    <p>Best regards,<br/>Training Team</p>
                //";
                string body = $@"
                            <p>Dear {trainingAttendanceDetail.EmployeeName},</p>
                            <p>Congratulations! You have successfully completed the training <b>{trainingAttendanceDetail.TrainingName}</b> on <b>{trainingAttendanceDetail.TrainingDate:dd-MMM-yyyy}</b>.</p>
                            <p>Please find attached certificate</p>
                            
                            <p>Best regards,<br/>Training Team</p>
                        ";
                // Send Mail With Attachment
                bool result = mail.SendMailWithCertificate(toEmail, subject, body, pdfBytes, $"Certificate_{empCode}.pdf");
                if (result)
                {
                    long updateResult = videoDal.UpdateMailSentCount(empCode, trainingId);
                    if (updateResult > 0)
                        return Json(new { success = true });
                    else
                        return Json(new { success = false, message = "Mail sent, but DB update failed." });
                }
                else
                {
                    return Json(new { success = false, message = "Mail sending failed." });
                }
            }
            catch (Exception ex)
            {
                // Log error
                return Json(new { success = false, message = ex.Message });
            }
        }

        public string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                ViewContext viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }

        public byte[] HtmlToPdf(string htmlString)
        {
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.ExternalLinksEnabled = true;   // CORRECT way
            converter.Options.JavaScriptEnabled = true;
           
            string baseUrl = "https://dummyimage.com/"; // dummy path for testing

            PdfDocument doc = converter.ConvertHtmlString(htmlString, baseUrl); // use baseUrl for relative images
            byte[] pdf = doc.Save();
            doc.Close();
            return pdf;
        }

        [HttpPost]
        public JsonResult SendAllCertificatesMail(int trainingId)
        {
            VideoDal videoDal = new VideoDal();
            Mail mail = new Mail();
            try
            {
                var attendees = videoDal.GetAttendanceList(trainingId).Where(a => a.MailSentCount == 0).ToList();
                int sentCount = 0, failCount = 0, updateFailCount = 0;
                List<string> errors = new List<string>();
                foreach (var attendee in attendees)
                {
                    try
                    {
                        // Reuse your single mail sending logic:
                        var trainingAttendanceDetail = videoDal.GetAttendanceDetailsById(attendee.EmployeeCode, trainingId, attendee.EmployeeEmail);
                        string certificateHtml = RenderRazorViewToString("CertificateViewforMail", trainingAttendanceDetail);
                        byte[] pdfBytes = HtmlToPdf(certificateHtml);
                        string subject = "Your Training Certificate";
                        //string body = $@"
                        //    <p>Dear {trainingAttendanceDetail.EmployeeName},</p>
                        //    <p>Congratulations! You have successfully completed the training <b>{trainingAttendanceDetail.TrainingName}</b> on <b>{trainingAttendanceDetail.TrainingDate:dd-MMM-yyyy}</b>.</p>
                        //    <p>Your certificate is attached to this email, and also displayed below for your reference:</p>
                        //    <br><br>
                        //    {certificateHtml}
                        //    <br><br>
                        //    <p>Best regards,<br/>Training Team</p>
                        //";
                        
                        string body = $@"
                            <p>Dear {trainingAttendanceDetail.EmployeeName},</p>
                            <p>Congratulations! You have successfully completed the training <b>{trainingAttendanceDetail.TrainingName}</b> on <b>{trainingAttendanceDetail.TrainingDate:dd-MMM-yyyy}</b>.</p>
                            <p>Please find attached certificate</p>
                            
                            <p>Best regards,<br/>Training Team</p>
                        ";
                        bool mailSent = mail.SendMailWithCertificate(attendee.EmployeeEmail, subject, body, pdfBytes, $"Certificate_{attendee.EmployeeCode}.pdf");
                        if (mailSent)
                        {
                            // Update MailSentCount in DB
                            var updateResult = videoDal.UpdateMailSentCount(attendee.EmployeeCode, trainingId);
                            if (updateResult > 0)
                            {
                                sentCount++;
                            }
                            else
                            {
                                updateFailCount++;
                                errors.Add($"Mail sent to {attendee.EmployeeEmail}, but DB update failed.");
                            }
                        }
                        else
                        {
                            failCount++;
                            errors.Add($"Mail sending failed for {attendee.EmployeeEmail}.");
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        errors.Add($"{attendee.EmployeeEmail}: {ex.Message}");
                    }
                }
                return Json(new
                {
                    success = true,
                    sent = sentCount,
                    failed = failCount,
                    updateFailed = updateFailCount,
                    errors = errors
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]        
        public ActionResult Download(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return new HttpStatusCodeResult((int)HttpStatusCode.BadRequest, "Missing fileName");

            // Use a PHYSICAL PATH here (e.g., C:\Uploads\Videos), not a URL.
            var basePath = ConfigurationManager.AppSettings["VideoBaseUrl"];
            if (string.IsNullOrWhiteSpace(basePath))
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, "VideoUploadPath is not configured");

            // Build and normalize paths
            var combinedPath = Path.Combine(basePath, fileName);
            var fullBasePath = Path.GetFullPath(basePath);
            var fullPath = Path.GetFullPath(combinedPath);

            // Ensure fullPath stays within base directory (path traversal protection)
            // Add a trailing separator to avoid prefix tricks (e.g., C:\Uploads vs C:\Uploads2)
            var basePathWithSeparator = fullBasePath.EndsWith(Path.DirectorySeparatorChar.ToString())
                ? fullBasePath
                : fullBasePath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(basePathWithSeparator, StringComparison.OrdinalIgnoreCase))
                return new HttpStatusCodeResult((int)HttpStatusCode.Forbidden);

            if (!System.IO.File.Exists(fullPath))
                return HttpNotFound("File not found");

            // Determine content type (MVC3/.NET 4.0 has no System.Web.MimeMapping)
            var contentType = GetContentTypeFromExtension(Path.GetExtension(fullPath));

            // Let MVC set Content-Disposition: attachment; filename="..."
            var downloadFileName = Path.GetFileName(fullPath);
            return File(fullPath, contentType, downloadFileName);
        }

        // Minimal mapping for common types; extend as needed
        private static string GetContentTypeFromExtension(string extension)
        {
            if (string.IsNullOrEmpty(extension)) return "application/octet-stream";

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".mp4", "video/mp4" },
            { ".webm", "video/webm" },
            { ".ogg", "video/ogg" },
            { ".mov", "video/quicktime" },
            { ".avi", "video/x-msvideo" },
            { ".wmv", "video/x-ms-wmv" },

            { ".mkv", "video/x-matroska" },
            { ".3gp", "video/3gpp" },

            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".gif", "image/gif" },

            { ".pdf", "application/pdf" },
            { ".zip", "application/zip" },
            { ".txt", "text/plain" }
        };

            string ct;
            return map.TryGetValue(extension, out ct) ? ct : "application/octet-stream";
        }


    }
}
