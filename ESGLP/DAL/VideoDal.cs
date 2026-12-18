using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using ESGLP.Models;
using System.DirectoryServices.ActiveDirectory;
using System.Web.Mvc;
using System.Reflection;
using System.Deployment.Internal;

namespace ESGLP.DAL
{
    public class VideoDal
    {
        DBConnection conn = null;

        public VideoDal()
        {
            conn = new DBConnection();
        }

        public long AddLoginDetails(string DomainID)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lst = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@DomainID", SqlDbType=SqlDbType.NVarChar, Value= DomainID }
                };
                res = conn.ExecuteScalar("ConnectVideo_LoginDetails_InsUpd", lst);

            }
            catch (Exception ex)
            {

                throw;
            }
            return res;
        }


        public List<VideoDetails> GetVideos()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<VideoDetails> listItems = new List<VideoDetails>();
            var dt = conn.ExecuteReader("[GetVideos]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            VideoDetails videoDetails = new VideoDetails();
                            videoDetails.Id = Convert.ToInt64(dr["ID"].ToString());
                            videoDetails.VideoPlayCount = Convert.ToInt32(dr["VideoPlayCount"].ToString());
                            videoDetails.Name = dr["Name"].ToString();
                            videoDetails.Title = dr["Title"].ToString();
                            videoDetails.VideoPath = dr["VideoPath"].ToString();
                            videoDetails.VideoURL = dr["VideoURL"].ToString();

                            listItems.Add(videoDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return listItems;
        }

        public List<SEForgeModel> GetSeforgeData()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<SEForgeModel> listItems = new List<SEForgeModel>();
            var dt = conn.ExecuteReader("[GetSEForgeKPIData]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            SEForgeModel sEForgeModel = new SEForgeModel
                            {
                                SrNo = dr["SrNo"].ToString(),
                                Plant = dr["Plant"].ToString(),
                                Location = dr["Location"].ToString(),
                                Details = dr["Details"].ToString(),
                                CorpHSEBUHead = dr["CorpHSEBUHead"].ToString(),
                                CorpHSEBUHeadEmail = dr["CorpHSEBUHeadEmail"].ToString(),
                                PlantHead = dr["PlantHead"].ToString(),
                                PlantHeadEmail = dr["PlantHeadEmail"].ToString(),
                                HSEHead = dr["HSEHead"].ToString(),
                                HSEHeadEmail = dr["HSEHeadEmail"].ToString(),
                                PlantMaintenanceMechanical = dr["PlantMaintenanceMechanical"].ToString(),
                                PlantMaintenanceMechanicalEmail = dr["PlantMaintenanceMechanicalEmail"].ToString(),
                                PlantMaintenanceElectrical = dr["PlantMaintenanceElectrical"].ToString(),
                                PlantMaintenanceElectricalEmail = dr["PlantMaintenanceElectricalEmail"].ToString(),
                                PlantHSEPrimary = dr["PlantHSEPrimary"].ToString(),
                                PlantHSEPrimaryEmail = dr["PlantHSEPrimaryEmail"].ToString(),
                                PlantHSESecondary = dr["PlantHSESecondary"].ToString(),
                                PlantHSESecondaryEmail = dr["PlantHSESecondaryEmail"].ToString(),
                                PlantSCMPrimary = dr["PlantSCMPrimary"].ToString(),
                                PlantSCMPrimaryEmail = dr["PlantSCMPrimaryEmail"].ToString(),
                                PlantSCMSecondary = dr["PlantSCMSecondary"].ToString(),
                                PlantSCMSecondaryEmail = dr["PlantSCMSecondaryEmail"].ToString(),
                                Logistics = dr["Logistics"].ToString(),
                                LogisticsEmail = dr["LogisticsEmail"].ToString()
                            };

                            listItems.Add(sEForgeModel);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return listItems;
        }

        public List<OMSData> GetOMSData()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<OMSData> listItems = new List<OMSData>();
            var dt = conn.ExecuteReader("[GetOMSKPIData]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            OMSData omsData = new OMSData
                            {
                                SrNo = dr["SrNo"].ToString(),
                                State = dr["State"].ToString(),
                                Location = dr["Location"].ToString(),
                                Details = dr["Details"].ToString(),
                                CorpHSEBUHead = dr["CorpHSEBUHead"].ToString(),
                                CorpHSEBUHeadEmail = dr["CorpHSEBUHeadEmail"].ToString(),
                                StateHead = dr["StateHead"].ToString(),
                                StateHeadEmail = dr["StateHeadEmail"].ToString(),
                                StateHSEHead = dr["StateHSEHead"].ToString(),
                                StateHSEHeadEmail = dr["StateHSEHeadEmail"].ToString(),
                                StateAdmin = dr["StateAdmin"].ToString(),
                                StateAdminEmail = dr["StateAdminEmail"].ToString(),
                                StateHR = dr["StateHR"].ToString(),
                                StateHREmail = dr["StateHREmail"].ToString(),
                                AreaOMSHRSPOC = dr["AreaOMSHRSPOC"].ToString(),
                                AreaOMSHRSPOCEmail = dr["AreaOMSHRSPOCEmail"].ToString(),
                                ProjectOMSSiteManager = dr["ProjectOMSSiteManager"].ToString(),
                                ProjectOMSSiteManagerEmail = dr["ProjectOMSSiteManagerEmail"].ToString(),
                                AreaHSERSSiteHSERPOC = dr["AreaHSERSSiteHSERPOC"].ToString(),
                                AreaHSERSSiteHSERPOCEmail = dr["AreaHSERSSiteHSERPOCEmail"].ToString(),
                                AreaAdminSiteAdminSPOC = dr["AreaAdminSiteAdminSPOC"].ToString(),
                                AreaAdminSiteAdminSPOCEmail = dr["AreaAdminSiteAdminSPOCEmail"].ToString(),
                                SiteStoresSPOC = dr["SiteStoresSPOC"].ToString(),
                                SiteStoresSPOCEmail = dr["SiteStoresSPOCEmail"].ToString()
                            };

                            listItems.Add(omsData);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return listItems;
        }


        public List<ProjectDataModel> GetProjectData()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<ProjectDataModel> listItems = new List<ProjectDataModel>();
            var dt = conn.ExecuteReader("[GetProjectKPIData]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            ProjectDataModel projectSPOC = new ProjectDataModel
                            {
                                SrNo = dr["SrNo"].ToString(),
                                State = dr["State"].ToString(),
                                WTGProjectsLocation = dr["WTGProjectsLocation"].ToString(),
                                Details = dr["Details"].ToString(),
                                CorpHSEBUHead = dr["CorpHSEBUHead"].ToString(),
                                CorpHSEBUHeadEmail = dr["CorpHSEBUHeadEmail"].ToString(),
                                StateProjectHead = dr["StateProjectHead"].ToString(),
                                StateProjectHeadEmail = dr["StateProjectHeadEmail"].ToString(),
                                ProjectManager = dr["ProjectManager"].ToString(),
                                ProjectManagerEmail = dr["ProjectManagerEmail"].ToString(),
                                HSEHead = dr["HSEHead"].ToString(),
                                HSEHeadEmail = dr["HSEHeadEmail"].ToString(),
                                SiteHSESPOC = dr["SiteHSESPOC"].ToString(),
                                SiteHSESPOCEmail = dr["SiteHSESPOCEmail"].ToString(),
                                SiteMaintenanceSPOC = dr["SiteMaintenanceSPOC"].ToString(),
                                SiteMaintenanceSPOCEmail = dr["SiteMaintenanceSPOCEmail"].ToString(),
                                SiteStoresSPOC = dr["SiteStoresSPOC"].ToString(),
                                SiteStoresSPOCEmail = dr["SiteStoresSPOCEmail"].ToString(),
                                StateAdmin = dr["StateAdmin"].ToString(),
                                StateAdminEmail = dr["StateAdminEmail"].ToString(),
                                ProjectsHR = dr["ProjectsHR"].ToString(),
                                ProjectsHREmail = dr["ProjectsHREmail"].ToString()
                            };

                            listItems.Add(projectSPOC);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return listItems;
        }
        public List<ManufacturingData> GetManufacturingData()
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            };

            List<ManufacturingData> listItems = new List<ManufacturingData>();
            var dt = conn.ExecuteReader("[GetManufacturingKPIData]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            ManufacturingData plantData = new ManufacturingData
                            {
                                SrNo = dr["Sr_No"].ToString(),
                                Plant = dr["Plant"].ToString(),
                                CorpHSEBUHead = dr["Corp_HSE_BU_Head"].ToString(),
                                EmailIDCorpHSEBUHead = dr["Email_ID_Corp_HSE_BU_Head"].ToString(),
                                PlantHead = dr["Plant_Head"].ToString(),
                                EmailIDPlantHead = dr["Email_ID_Plant_Head"].ToString(),
                                HSEHead = dr["HSE_Head"].ToString(),
                                EmailIDHSEHead = dr["Email_ID_HSE_Head"].ToString(),
                                PlantQHSE = dr["Plant_QHSE"].ToString(),
                                EmailIDPlantQHSE = dr["Email_ID_Plant_QHSE"].ToString(),
                                HSEHeadMaintenance = dr["HSE_Head_Maintenance"].ToString(),
                                EmailIDHSEHeadMaintenance = dr["Email_ID_HSE_Head_Maintenance"].ToString(),
                                PlantHR = dr["Plant_HR"].ToString(),
                                EmailIDPlantHR = dr["Email_ID_Plant_HR"].ToString(),
                                PlantAdmin = dr["Plant_Admin"].ToString(),
                                EmailIDPlantAdmin = dr["Email_ID_Plant_Admin"].ToString(),
                                PlantStores = dr["Plant_Stores"].ToString(),
                                EmailIDPlantStores = dr["Email_ID_Plant_Stores"].ToString(),
                                PlantOHC = dr["Plant_OHC"].ToString(),
                                EmailIDPlantOHC = dr["Email_ID_Plant_OHC"].ToString()
                            };

                            listItems.Add(plantData);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return listItems;
        }

        public VideoDetails GetVideoById(int id)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter { ParameterName="@ID", SqlDbType=SqlDbType.BigInt, Value=id },

            };

            VideoDetails videoDetails = new VideoDetails();
            var dt = conn.ExecuteReader("[GetVideosById]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {

                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        videoDetails.Id = Convert.ToInt64(dr["ID"].ToString());
                        videoDetails.VideoPlayCount = Convert.ToInt32(dr["VideoPlayCount"].ToString());
                        videoDetails.Name = dr["Name"].ToString();
                        videoDetails.Title = dr["Title"].ToString();
                        videoDetails.VideoPath = dr["VideoPath"].ToString();
                        videoDetails.VideoURL = dr["VideoURL"].ToString();


                    }
                }

            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return videoDetails;

        }

        public List<VideoDetails> GetVideosESGL(int type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
             new SqlParameter { ParameterName="@Type", SqlDbType=SqlDbType.Int, Value= type }
            };

            List<VideoDetails> listItems = new List<VideoDetails>();
            var dt = conn.ExecuteReader("[GetVideosESGL]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            VideoDetails videoDetails = new VideoDetails();
                            videoDetails.Id = Convert.ToInt64(dr["ID"].ToString());
                            videoDetails.VideoPlayCount = Convert.ToInt32(dr["VideoPlayCount"].ToString());
                            videoDetails.Name = dr["Name"].ToString();
                            videoDetails.Title = dr["Title"].ToString();
                            videoDetails.VideoPath = dr["VideoPath"].ToString();
                            videoDetails.VideoURL = dr["VideoURL"].ToString();
                            videoDetails.Type = Convert.ToInt32(dr["VideoType"].ToString());
                            videoDetails.UPDATED_ON = dr["UPDATED_ON"] != DBNull.Value
                              ? Convert.ToDateTime(dr["UPDATED_ON"])
                               : DateTime.MinValue;
                            listItems.Add(videoDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return listItems;
        }


        public List<VideoUpload> GetAllVideosByCategory(string categoryName)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
        {
        new SqlParameter { ParameterName = "@CategoryName", SqlDbType = SqlDbType.NVarChar, Value = categoryName }
         };

            List<VideoUpload> videoList = new List<VideoUpload>();

            try
            {
                var dt = conn.ExecuteReader("[ShowVideoByCategoryName]", lstParam);

                // Debug: Print all column names
                foreach (DataColumn column in dt.Columns)
                {
                    Console.WriteLine("Column: " + column.ColumnName);
                }

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            VideoUpload video = new VideoUpload
                            {
                                Id = dr["Id"] != DBNull.Value ? Convert.ToInt64(dr["Id"]) : 0,
                                DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0,
                                FileName = dr["FileName"].ToString(),
                                FileSize = dr["FileSize"].ToString(),
                                VideoTitle = dr["VideoTitle"].ToString(),
                                VideoType = dr["VideoType"].ToString(), // Ensure alias matches the SQL query
                                SubmittedBy = dr["SubmittedBy"].ToString(),
                                UpdatedBy = dr["UpdatedBy"].ToString(),
                                SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null,
                                UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null,
                                IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"])
                            };

                            videoList.Add(video);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching videos: " + e.Message);
            }

            return videoList;
        }




        public List<DocumentDetails> GetAllDocumentsByCategory(string categoryName)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
    {
        new SqlParameter { ParameterName = "@CategoryName", SqlDbType = SqlDbType.NVarChar, Value = categoryName }
    };

            List<DocumentDetails> documentList = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[ShowDocumentsByCategoryName]", lstParam);

                // Debug: Print all column names (optional for debugging)
                foreach (DataColumn column in dt.Columns)
                {
                    Console.WriteLine("Column: " + column.ColumnName);
                }

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            DocumentDetails document = new DocumentDetails
                            {
                                DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0,
                                DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0,
                                FileName = dr["FileName"]?.ToString(),
                                FileSize = dr["FileSize"]?.ToString(),
                                DocTitle = dr["DocTitle"]?.ToString(),
                                DocType = dr["DocType"]?.ToString(), // Ensure alias matches the SQL query
                                SubmittedBy = dr["SubmittedBy"]?.ToString(),
                                UpdatedBy = dr["UpdatedBy"]?.ToString(),
                                SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null,
                                UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null,
                                IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                                DocumentPath = dr["DocumentPath"]?.ToString(),
                                DocumentURL = dr["DocumentURL"]?.ToString()
                            };

                            documentList.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching documents: " + e.Message);
            }

            return documentList;
        }

        public List<VideoDetails> GetVideoCategories()
        {
            List<VideoDetails> categoryList = new List<VideoDetails>();
            var dt = conn.ExecuteReader("GetVideoCategories");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    VideoDetails category = new VideoDetails
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        CategoryName = dr["CategoryName"].ToString(),

                    };
                    categoryList.Add(category);
                }
            }

            return categoryList;
        }


        public List<VideoDetails> GetDocumentCategories()
        {
            List<VideoDetails> categoryList = new List<VideoDetails>();
            var dt = conn.ExecuteReader("GetDocumentCategories");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    VideoDetails category = new VideoDetails
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        CategoryName = dr["CategoryName"].ToString(),

                    };
                    categoryList.Add(category);
                }
            }

            return categoryList;
        }

        public long InsertVideoDetails(List<VideoDetails> videoModels)
        {
            long result = 0;

            try
            {
                foreach (var videoModel in videoModels)
                {
                    List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoURL", SqlDbType = SqlDbType.VarChar, Value = videoModel.VideoURL ?? "" },
                new SqlParameter { ParameterName = "@VideoPath", SqlDbType = SqlDbType.VarChar, Value = videoModel.VideoPath ?? "" },
                new SqlParameter { ParameterName = "@Title", SqlDbType = SqlDbType.VarChar, Value = videoModel.Title ?? "" },
                new SqlParameter { ParameterName = "@Type", SqlDbType = SqlDbType.Int, Value = videoModel.Type },
                new SqlParameter { ParameterName = "@VideoName", SqlDbType = SqlDbType.VarChar, Value = videoModel.VideoName ?? "" },
                new SqlParameter { ParameterName = "@DomainId", SqlDbType = SqlDbType.Int, Value = videoModel.DomainId }

            };

                    result += conn.ExecuteScalar("[SP_InsertVideoUploadsDetails]", lstParam);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public long UpdateVideoDetails(VideoUpload videoModel,string DomainID)
        {
            long result = 0;

            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = videoModel.Id },
            new SqlParameter { ParameterName = "@VideoTitle", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoTitle ?? "" },
            new SqlParameter { ParameterName = "@VideoType", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoType ?? "" },
            new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.NVarChar, Value = DomainID },
            };

            try
            {
                result = conn.ExecuteScalar("[UpdateUploadedVideoDetails]", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public long InsertVideoDetails(VideoUpload videoModel)
        {
            long result = 0;

            List<SqlParameter> lstParam = new List<SqlParameter>
        {
        new SqlParameter { ParameterName = "@DomainId", SqlDbType = SqlDbType.Int, Value = videoModel.DomainId },
        new SqlParameter { ParameterName = "@FileName", SqlDbType = SqlDbType.NVarChar, Value = videoModel.FileName ?? "" },
        new SqlParameter { ParameterName = "@FileSize", SqlDbType = SqlDbType.NVarChar, Value = videoModel.FileSize ?? "" },
        new SqlParameter { ParameterName = "@VideoTitle", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoTitle ?? "" },
        new SqlParameter { ParameterName = "@VideoType", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoType ?? "" },
        new SqlParameter{ ParameterName =  "@VideoURL", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoURL ?? "" },
        new SqlParameter { ParameterName = "@VideoPath", SqlDbType = SqlDbType.NVarChar, Value = videoModel.VideoPath ?? "" },
        new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.NVarChar, Value = videoModel.SubmittedBy ?? "" },
        new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.NVarChar, Value = videoModel.UpdatedBy ?? "" },
        new SqlParameter { ParameterName = "@SubmittedOn", SqlDbType = SqlDbType.DateTime, Value = videoModel.SubmittedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = videoModel.UpdatedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@IsActive", SqlDbType = SqlDbType.Bit, Value = videoModel.IsActive }
         };

            try
            {
                result = conn.ExecuteScalar("[SaveVideoUpload]", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public long InsertDocumentDetails(DocumentDetails DocModel)
        {
            long result = 0;

            List<SqlParameter> lstParam = new List<SqlParameter>
        {
        new SqlParameter { ParameterName = "@DomainId", SqlDbType = SqlDbType.Int, Value = DocModel.DomainId },
        new SqlParameter { ParameterName = "@FileName", SqlDbType = SqlDbType.NVarChar, Value = DocModel.FileName ?? "" },
        new SqlParameter { ParameterName = "@FileSize", SqlDbType = SqlDbType.NVarChar, Value = DocModel.FileSize ?? "" },
        new SqlParameter { ParameterName = "@DocType", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocType ?? "" },
        new SqlParameter { ParameterName = "@DocTitle", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocTitle ?? "" },
        new SqlParameter { ParameterName = "@DocumentURL", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocumentURL ?? "" },
        new SqlParameter { ParameterName = "@DocumentPath", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocumentPath ?? "" },
        new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.NVarChar, Value = DocModel.SubmittedBy ?? "" },
        new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.NVarChar, Value = DocModel.UpdatedBy ?? "" },
        new SqlParameter { ParameterName = "@SubmittedOn", SqlDbType = SqlDbType.DateTime, Value = DocModel.SubmittedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = DocModel.UpdatedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@IsActive", SqlDbType = SqlDbType.Bit, Value = DocModel.IsActive }
         };

            try
            {
                result = conn.ExecuteScalar("[SaveDocumentUpload]", lstParam);
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }


        public long InsertDocumentDetailsSlamBook(DocumentDetails DocModel)
        {
            long result = 0;

            List<SqlParameter> lstParam = new List<SqlParameter>
        {
        new SqlParameter { ParameterName = "@DomainId", SqlDbType = SqlDbType.Int, Value = DocModel.DomainId },
        new SqlParameter { ParameterName = "@FileName", SqlDbType = SqlDbType.NVarChar, Value = DocModel.FileName ?? "" },
        new SqlParameter { ParameterName = "@FileSize", SqlDbType = SqlDbType.NVarChar, Value = DocModel.FileSize ?? "" },
        new SqlParameter { ParameterName = "@DocTitle", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocTitle ?? "" },
        new SqlParameter { ParameterName = "@DocumentURL", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocumentURL ?? "" },
        new SqlParameter { ParameterName = "@DocumentPath", SqlDbType = SqlDbType.NVarChar, Value = DocModel.DocumentPath ?? "" },
        new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.NVarChar, Value = DocModel.SubmittedBy ?? "" },
        new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.NVarChar, Value = DocModel.UpdatedBy ?? "" },
        new SqlParameter { ParameterName = "@SubmittedOn", SqlDbType = SqlDbType.DateTime, Value = DocModel.SubmittedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = DocModel.UpdatedOn ?? DateTime.Now },
        new SqlParameter { ParameterName = "@IsActive", SqlDbType = SqlDbType.Bit, Value = DocModel.IsActive }
         };

            try
            {
                result = conn.ExecuteScalar("[SaveDocumentUploadSlamBook]", lstParam);
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public List<VideoUpload> GetAllVideoDetails()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<VideoUpload> videoDetails = new List<VideoUpload>();

            try
            {
                var dt = conn.ExecuteReader("[GetAllVideoUploads]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        VideoUpload video = new VideoUpload();

                        if (dr != null)
                        {
                            video.Id = dr["Id"] != DBNull.Value ? Convert.ToInt64(dr["Id"]) : 0;
                            video.DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0;
                            video.FileName = dr["FileName"].ToString();
                            video.FileSize = dr["FileSize"].ToString();
                            video.VideoTitle = dr["VideoTitle"].ToString();
                            video.VideoType = dr["VideoType"].ToString();
                            video.SubmittedBy = dr["SubmittedBy"].ToString();
                            video.UpdatedBy = dr["UpdatedBy"].ToString();
                            video.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            video.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            video.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            videoDetails.Add(video);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }

            return videoDetails;
        }


        public List<DocumentDetails> GetAllDocumentDetails()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<DocumentDetails> documentDetails = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[GetAllDocumentDetails]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DocumentDetails document = new DocumentDetails();

                        if (dr != null)
                        {
                            document.DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0;
                            document.DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0;
                            document.FileName = dr["FileName"].ToString();
                            document.FileSize = dr["FileSize"].ToString();
                            document.DocType = dr["DocType"].ToString();
                            document.DocTitle = dr["DocTitle"].ToString();
                            document.SubmittedBy = dr["SubmittedBy"].ToString();
                            document.UpdatedBy = dr["UpdatedBy"].ToString();
                            document.SubmittedOnStr = DateTime.Parse(dr.Table.Columns.Contains("SubmittedOn") ? dr["SubmittedOn"].ToString() : "").ToString("dd/MMM/yyyy");
                            document.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            document.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            document.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            // Add the document to the list
                            documentDetails.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return documentDetails;
        }


        public List<DocumentDetails> GetAllDocumentDetailsSlamBook()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<DocumentDetails> documentDetails = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[GetAllDocumentDetailsSlamBook]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DocumentDetails document = new DocumentDetails();

                        if (dr != null)
                        {
                            document.DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0;
                            document.DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0;
                            document.FileName = dr["FileName"].ToString();
                            document.FileSize = dr["FileSize"].ToString();
                            document.DocTitle = dr["DocTitle"].ToString();
                            document.SubmittedBy = dr["SubmittedBy"].ToString();
                            document.UpdatedBy = dr["UpdatedBy"].ToString();
                            document.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            document.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            document.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            // Add the document to the list
                            documentDetails.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return documentDetails;
        }



        public long DeleteVideoDetails(int Id)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
              new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value =Id},
            };
            try
            {
                result = conn.ExecuteScalar("DeleteVideoById", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }


        public long DeleteDocumentDetails(int DocumentId)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            new SqlParameter { ParameterName = "@DocumentId", SqlDbType = SqlDbType.Int, Value = DocumentId }
            };
            try
            {
                result = conn.ExecuteScalar("DeleteDocumentById", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }



        public long DeleteDocumnetMasterDetailsSlamBook(int DocumentId)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
            new SqlParameter { ParameterName = "@DocumentId", SqlDbType = SqlDbType.Int, Value = DocumentId }
            };
            try
            {
                result = conn.ExecuteScalar("DeleteDocumentByIdSlamBook", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }



        public List<VideoUpload> GetAllDeactiveVideo()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<VideoUpload> videoDetails = new List<VideoUpload>();

            try
            {
                var dt = conn.ExecuteReader("[GetDeactivatedVideos]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        VideoUpload video = new VideoUpload();

                        if (dr != null)
                        {
                            video.Id = dr["Id"] != DBNull.Value ? Convert.ToInt64(dr["Id"]) : 0;
                            video.FileName = dr["FileName"].ToString();
                            video.FileSize = dr["FileSize"].ToString();
                            video.VideoTitle = dr["VideoTitle"].ToString();
                            video.VideoType = dr["VideoType"].ToString();
                            videoDetails.Add(video);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }

            return videoDetails;
        }
        public List<DocumentDetails> GetAllDeactiveDocuments()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<DocumentDetails> documentDetails = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[GetDeactivatedDocuments]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DocumentDetails document = new DocumentDetails();

                        if (dr != null)
                        {
                            document.DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0;
                            document.FileName = dr["FileName"].ToString();
                            document.FileSize = dr["FileSize"].ToString();
                            document.DocTitle = dr["DocTitle"].ToString();
                            document.DocType = dr["DocType"].ToString();
                            documentDetails.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("Error fetching deactivated documents: " + e.Message, e);
            }

            return documentDetails;
        }

        public List<DocumentDetails> GetAllDeactiveDocumentsSlamBook()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<DocumentDetails> documentDetails = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[GetDeactivatedDocumentsSlamBook]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DocumentDetails document = new DocumentDetails();

                        if (dr != null)
                        {
                            document.DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0;
                            document.FileName = dr["FileName"].ToString();
                            document.FileSize = dr["FileSize"].ToString();
                            document.DocTitle = dr["DocTitle"].ToString();
                            documentDetails.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("Error fetching deactivated documents: " + e.Message, e);
            }

            return documentDetails;
        }

        public long RevertVideoDetails(int Id)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
        {
           new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value =Id},         };

            try
            {
                result = conn.ExecuteScalar("RevertVideo", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public long RevertDocumentDetails(int DocumentId)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
         {
        new SqlParameter { ParameterName = "@DocumentId", SqlDbType = SqlDbType.Int, Value = DocumentId }
         };

            try
            {

                result = conn.ExecuteScalar("RevertDocument", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return result;
        }

        public long RevertDocumentDetailsSlamBook(int DocumentId)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
         {
        new SqlParameter { ParameterName = "@DocumentId", SqlDbType = SqlDbType.Int, Value = DocumentId }
         };

            try
            {

                result = conn.ExecuteScalar("RevertDocumentSlamBook", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return result;
        }



        public List<DocumentDetails> GetLatestDoc()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<DocumentDetails> documentDetails = new List<DocumentDetails>();

            try
            {
                var dt = conn.ExecuteReader("[GetAllDocumentDetails]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        DocumentDetails document = new DocumentDetails();

                        if (dr != null)
                        {
                            document.DocumentId = dr["DocumentId"] != DBNull.Value ? Convert.ToInt32(dr["DocumentId"]) : 0;
                            document.DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0;
                            document.FileName = dr["FileName"].ToString();
                            document.FileSize = dr["FileSize"].ToString();
                            document.DocType = dr["DocType"].ToString();
                            document.DocTitle = dr["DocTitle"].ToString();
                            document.SubmittedBy = dr["SubmittedBy"].ToString();
                            document.UpdatedBy = dr["UpdatedBy"].ToString();
                            document.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            document.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            document.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            // Add the document to the list
                            documentDetails.Add(document);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return documentDetails;
        }
        public List<VideoUpload> GetLatestVideo()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<VideoUpload> videoDetails = new List<VideoUpload>();

            try
            {
                var dt = conn.ExecuteReader("[GetAllVideoUploads]", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        VideoUpload video = new VideoUpload();

                        if (dr != null)
                        {
                            video.Id = dr["Id"] != DBNull.Value ? Convert.ToInt64(dr["Id"]) : 0;
                            video.DomainId = dr["DomainId"] != DBNull.Value ? Convert.ToInt32(dr["DomainId"]) : 0;
                            video.FileName = dr["FileName"].ToString();
                            video.FileSize = dr["FileSize"].ToString();
                            video.VideoTitle = dr["VideoTitle"].ToString();
                            video.VideoType = dr["VideoType"].ToString();
                            video.SubmittedBy = dr["SubmittedBy"].ToString();
                            video.UpdatedBy = dr["UpdatedBy"].ToString();
                            video.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            video.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            video.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            videoDetails.Add(video);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }

            return videoDetails;
        }

        public string GetTranningMaxDate(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetTranningMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }


        public string GetDocumentMaxDate(int CategoryFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
         {
             new SqlParameter { ParameterName = "@CategoryFilter", SqlDbType = SqlDbType.Int, Value = CategoryFilter }
         };

            try
            {
                var result = conn.ExecuteReader("[GetDocumentMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetFactMaxDate(int FactCategoryFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
        {
            new SqlParameter { ParameterName = "@FactCategoryFilter", SqlDbType = SqlDbType.Int, Value = FactCategoryFilter }
        };

            try
            {
                var result = conn.ExecuteReader("[GetFactMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetAcrossSuzlonGroupMaxDate(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetAcrossSuzlonGroupMaxDateMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetRewardsRecognitionsMaxDate()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            };

            try
            {
                var result = conn.ExecuteReader("[GetRewardsRecognitionsMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public string GetProductSustainabilityMaxDate()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            };

            try
            {
                var result = conn.ExecuteReader("[GetProductSustainabilityMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public string GetSupplierSustainabilityMaxDate()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            };

            try
            {
                var result = conn.ExecuteReader("[GetSupplierSustainabilityMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetActionPlanMaxDate()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            };

            try
            {
                var result = conn.ExecuteReader("[GetActionPlanMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetSurveyAssessmentsMaxDate()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
            };

            try
            {
                var result = conn.ExecuteReader("[GetSurveyAssessmentsMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public string GetAchiversMaxDate(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetAchiversMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public string GetBadgeHoldersMaxDate(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetBadgeHoldersMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }

        public string GetBusinessUnitMaxDate(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetBusinessUnitMaxDate]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public string GetBusinessUnitMaxDateForInsideTabs(int VideoTypeFilter)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@VideoTypeFilter", SqlDbType = SqlDbType.Int, Value = VideoTypeFilter }
            };

            try
            {
                var result = conn.ExecuteReader("[GetBusinessUnitMaxDateForInsideTabs]", lstParam);
                string firstValueAsString = result.Rows[0][0].ToString();

                return firstValueAsString;
            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            return string.Empty;
        }
        public long InsertFactDetails(UploadFact factModel)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
             {
                 new SqlParameter { ParameterName = "@FactTitle", SqlDbType = SqlDbType.VarChar, Value = factModel.FactTitle ?? "" },
                 new SqlParameter { ParameterName = "@FactDescription", SqlDbType = SqlDbType.Text, Value = factModel.FactDescription ?? "" },
                 new SqlParameter { ParameterName = "@factCategory", SqlDbType = SqlDbType.Text, Value = factModel.FactCategory ?? "" },
                 new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.VarChar, Value = factModel.SubmittedBy ?? (object)DBNull.Value },
                 new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = factModel.UpdatedBy ?? (object)DBNull.Value },
                 new SqlParameter { ParameterName = "@SubmittedOn", SqlDbType = SqlDbType.DateTime, Value = factModel.SubmittedOn ?? DateTime.Now },
                 new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = factModel.UpdatedOn ?? DateTime.Now },
                 new SqlParameter { ParameterName = "@IsActive", SqlDbType = SqlDbType.Bit, Value = true }
             };

                result = conn.ExecuteScalar("[SP_InsertFactDetails]", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }


        public List<UploadFact> GetFactCategories()
        {
            List<UploadFact> categoryList = new List<UploadFact>();

            var dt = conn.ExecuteReader("GetFactCategories");

            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];

                    UploadFact category = new UploadFact
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        FactCategory = dr["CategoryName"].ToString()
                    };

                    categoryList.Add(category);
                }
            }

            return categoryList;
        }


        public List<UploadFact> GetAllFactDetails()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<UploadFact> factDetails = new List<UploadFact>();

            try
            {
                var dt = conn.ExecuteReader("GetAllFactDetails", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        UploadFact fact = new UploadFact();

                        if (dr != null)
                        {
                            fact.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                            fact.FactTitle = dr["FactTitle"].ToString();
                            fact.FactDescription = dr["FactDescription"].ToString();
                            fact.FactCategory = dr["FactCategory"].ToString();
                            fact.CategoryName = dr["CategoryName"].ToString();
                            fact.SubmittedBy = dr["SubmittedBy"].ToString();
                            fact.UpdatedBy = dr["UpdatedBy"].ToString();
                            fact.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            fact.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            fact.IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            factDetails.Add(fact);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching fact details: " + e.Message);
            }

            return factDetails;
        }

        public long DeactiveFact(int Id)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
              new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value =Id},
            };
            try
            {
                result = conn.ExecuteScalar("DeactiveFactByID", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public List<UploadFact> GetAllDeactiveFact()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();

            List<UploadFact> factDetails = new List<UploadFact>();

            try
            {
                var dt = conn.ExecuteReader("GetDeactivatedFacts", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        UploadFact fact = new UploadFact();

                        if (dr != null)
                        {
                            fact.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                            fact.FactTitle = dr["FactTitle"].ToString();
                            fact.FactDescription = dr["FactDescription"].ToString();
                            fact.FactCategory = dr["FactCategory"].ToString();
                            fact.CategoryName = dr["CategoryName"].ToString();
                            fact.SubmittedBy = dr["SubmittedBy"].ToString();
                            fact.UpdatedBy = dr["UpdatedBy"].ToString();
                            fact.SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null;
                            fact.UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null;
                            factDetails.Add(fact);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching deactivated facts: " + e.Message);
            }

            return factDetails;
        }

        public long RevertfactDetails(int Id)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
        {
           new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value =Id},         };

            try
            {
                result = conn.ExecuteScalar("RevertFact", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public long UpdateFactDetails(UploadFact factModel)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
             {

                 new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value = factModel.Id },
                 new SqlParameter { ParameterName = "@FactTitle", SqlDbType = SqlDbType.VarChar, Value = factModel.FactTitle ?? "" },
                 new SqlParameter { ParameterName = "@FactDescription", SqlDbType = SqlDbType.Text, Value = factModel.FactDescription ?? "" },
                 new SqlParameter { ParameterName = "@factCategory", SqlDbType = SqlDbType.Text, Value = factModel.FactCategory ?? "" },
                 new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.VarChar, Value = factModel.SubmittedBy ?? (object)DBNull.Value },
                 new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = factModel.UpdatedBy ?? (object)DBNull.Value },


             };

                result = conn.ExecuteScalar("UpdateFactDetails", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }
        public long UpdateSlamDetails(DocumentDetails documentDetails)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
             {

                 new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.Int, Value = documentDetails.DocumentId },
                 new SqlParameter { ParameterName = "@DocTitle", SqlDbType = SqlDbType.VarChar, Value = documentDetails.DocTitle ?? "" },
                 new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = documentDetails.UpdatedBy ?? (object)DBNull.Value },

             };

                result = conn.ExecuteScalar("UpdateDocumentUploadSlamBook", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public List<UploadFact> GetFactsByCategory(int factCategory)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
          {
              new SqlParameter { ParameterName="@FactCategory", SqlDbType=SqlDbType.Int, Value=factCategory }
          };

            List<UploadFact> factList = new List<UploadFact>();
            var dt = conn.ExecuteReader("ShowFactsByCategory", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        UploadFact fact = new UploadFact
                        {
                            Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0,
                            FactTitle = dr["FactTitle"].ToString(),
                            FactDescription = dr["FactDescription"].ToString(),
                            FactCategory = dr["FactCategory"].ToString(),
                            CategoryName = dr["CategoryName"].ToString(),
                            SubmittedBy = dr["SubmittedBy"].ToString(),
                            UpdatedBy = dr["UpdatedBy"].ToString(),
                            SubmittedOn = dr["SubmittedOn"] != DBNull.Value ? Convert.ToDateTime(dr["SubmittedOn"]) : (DateTime?)null,
                            UpdatedOn = dr["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedOn"]) : (DateTime?)null
                        };

                        factList.Add(fact);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching facts: " + e.Message);
            }

            return factList;
        }

        public long InsertTrainingDetails(TrainingDetail TrainingModel)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
             {
                 new SqlParameter { ParameterName = "@TrainingName", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.TrainingName ?? "" },
                 new SqlParameter { ParameterName = "@TrainingDate", SqlDbType = SqlDbType.Text, Value = TrainingModel.TrainingDate ?? "" },
                 new SqlParameter { ParameterName = "@SubmittedBy", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.SUBMITTED_BY ?? (object)DBNull.Value },
                 new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.UPDATED_BY ?? (object)DBNull.Value },
                 new SqlParameter { ParameterName = "@SubmittedOn", SqlDbType = SqlDbType.DateTime, Value = TrainingModel.SUBMITTED_ON},
                 new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = TrainingModel.UPDATED_ON},

                };

                result = conn.ExecuteScalar("[SP_InsertTrainingDetails]", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }
        public long UpdateTrainingDetails(TrainingDetail TrainingModel)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {
                  new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = TrainingModel.Id },
                  new SqlParameter { ParameterName = "@TrainingName", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.TrainingName ?? "" },
                  new SqlParameter { ParameterName = "@TrainingDate", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.TrainingDate ?? "" },
                  new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = TrainingModel.UPDATED_BY ?? (object)DBNull.Value },
                  new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = TrainingModel.UPDATED_ON }
                };

                result = Convert.ToInt64(conn.ExecuteScalar("[SP_UpdateTrainingDetails]", lstParam));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }
        public long DeactivateTraining(long trainingId, string updatedBy, DateTime updatedOn)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
        {
            new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = trainingId },
            new SqlParameter { ParameterName = "@UpdatedBy", SqlDbType = SqlDbType.VarChar, Value = updatedBy ?? (object)DBNull.Value },
            new SqlParameter { ParameterName = "@UpdatedOn", SqlDbType = SqlDbType.DateTime, Value = updatedOn }
        };

                result = Convert.ToInt64(conn.ExecuteScalar("[SP_DeactivateTraining]", lstParam));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }
        public List<TrainingDetail> GetTrainingDetails()
        {
            List<SqlParameter> lstParam = new List<SqlParameter>();
            List<TrainingDetail> trainingDetails = new List<TrainingDetail>();

            try
            {
                var dt = conn.ExecuteReader("SP_GetTrainingDetails", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        TrainingDetail training = new TrainingDetail();

                        if (dr != null)
                        {
                            training.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                            training.TrainingName = dr["TrainingName"].ToString();
                            training.TrainingDate = Convert.ToDateTime(dr["TrainingDate"]).ToString("dd-MM-yyyy");
                            training.TotalAttendees = dr["TotalAttendees"] != DBNull.Value ? Convert.ToInt32(dr["TotalAttendees"]) : 0;
                            training.CertificateProvided = dr["CertificateProvided"] != DBNull.Value ? Convert.ToInt32(dr["CertificateProvided"]) : 0;
                            // Add other fields if needed
                            trainingDetails.Add(training);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching training details: " + e.Message);
            }

            return trainingDetails;
        }

        public TrainingDetail GetTrainingDetailsById(int id)
        {
            TrainingDetail training = null;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = id }
                };

                var dt = conn.ExecuteReader("SP_GetTrainingDetailsById", lstParam);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    training = new TrainingDetail();

                    training.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                    training.TrainingName = dr["TrainingName"] != DBNull.Value ? dr["TrainingName"].ToString() : "";
                    training.TrainingDate = Convert.ToDateTime(dr["TrainingDate"]).ToString("dd-MM-yyyy");
                    // Add other fields as needed
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching training details: " + e.Message);
            }

            return training;
        }

        public long SaveAttendanceDetails(TrainingAttendanceDetail TrainingModel)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {
                 new SqlParameter("@TrainingId", SqlDbType.Int) { Value = TrainingModel.TrainingId },
                new SqlParameter("@TrainingName", SqlDbType.NVarChar, 200) { Value = TrainingModel.TrainingName ?? "" },
                new SqlParameter("@EmployeeCode", SqlDbType.NVarChar, 50) { Value = TrainingModel.EmployeeCode},
                new SqlParameter("@EmployeeName", SqlDbType.NVarChar, 200) { Value = TrainingModel.EmployeeName ?? "" },
                new SqlParameter("@EmployeeEmail", SqlDbType.NVarChar, 200) { Value = TrainingModel.EmployeeEmail ?? "" },
                //new SqlParameter("@DomainId", SqlDbType.NVarChar, 100) { Value = TrainingModel.DomainId ?? "" },
                new SqlParameter("@SUBMITTED_BY", SqlDbType.NVarChar, 100) { Value = TrainingModel.SUBMITTED_BY ?? "" },
                new SqlParameter("@UPDATED_BY", SqlDbType.NVarChar, 100) { Value = TrainingModel.UPDATED_BY ?? "" },
                new SqlParameter("@SUBMITTED_ON", SqlDbType.DateTime) { Value = TrainingModel.SUBMITTED_ON },
                new SqlParameter("@UPDATED_ON", SqlDbType.DateTime) { Value = TrainingModel.UPDATED_ON }

                };

                result = conn.ExecuteScalar("[SP_SaveAttendanceDetails]", lstParam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }

        public List<TrainingAttendanceDetail> GetAttendanceList(int id)
        {
            List<SqlParameter> lstParam = new List<SqlParameter>
    {
        new SqlParameter("@TrainingId", SqlDbType.Int) { Value = id }
    };

            List<TrainingAttendanceDetail> trainingDetails = new List<TrainingAttendanceDetail>();

            try
            {
                var dt = conn.ExecuteReader("SP_GetAttendanceListByTranningId", lstParam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        TrainingAttendanceDetail training = new TrainingAttendanceDetail();

                        if (dr != null)
                        {
                            training.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                            training.TrainingName = dr["TrainingName"].ToString();
                            training.TrainingId = dr["TrainingId"] != DBNull.Value ? Convert.ToInt32(dr["TrainingId"]) : 0;
                            training.MailSentCount = dr["MailSentCount"] != DBNull.Value ? Convert.ToInt32(dr["MailSentCount"]) : 0;
                            training.EmployeeCode = dr["EmployeeCode"] != DBNull.Value ? Convert.ToInt64(dr["EmployeeCode"]) : (long?)null;
                            training.EmployeeName = dr["EmployeeName"] != DBNull.Value ? dr["EmployeeName"].ToString() : "";
                            training.EmployeeEmail = dr["EmployeeEmail"] != DBNull.Value ? dr["EmployeeEmail"].ToString() : "";
                            training.DomainId = dr["DomainId"] != DBNull.Value ? dr["DomainId"].ToString() : "";
                            training.TrainingDate = Convert.ToDateTime(dr["TrainingDate"]).ToString("dd-MM-yyyy");
                            // Add other fields here if needed
                            trainingDetails.Add(training);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching training details: " + e.Message);
            }

            return trainingDetails;
        }


        public TrainingAttendanceDetail GetAttendanceDetailsById(long? empCode, int trainingId,string email)
        {
            TrainingAttendanceDetail training = null;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {
                    new SqlParameter("@empCode", SqlDbType.Int) { Value = empCode },
                    new SqlParameter("@email", SqlDbType.VarChar) { Value = email },
                    new SqlParameter("@trainingId", SqlDbType.Int) { Value = trainingId }
                };

                var dt = conn.ExecuteReader("SP_GetAttendanceDetailsById", lstParam);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    training = new TrainingAttendanceDetail();

                    training.Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0;
                    training.TrainingName = dr["TrainingName"].ToString();
                    training.TrainingId = dr["TrainingId"] != DBNull.Value ? Convert.ToInt32(dr["TrainingId"]) : 0;
                    training.EmployeeCode = dr["EmployeeCode"] != DBNull.Value ? Convert.ToInt64(dr["EmployeeCode"]) : (long?)null;
                    training.EmployeeName = dr["EmployeeName"] != DBNull.Value ? dr["EmployeeName"].ToString() : "";
                    training.EmployeeEmail = dr["EmployeeEmail"] != DBNull.Value ? dr["EmployeeEmail"].ToString() : "";
                    training.DomainId = dr["DomainId"] != DBNull.Value ? dr["DomainId"].ToString() : "";
                    training.TrainingDate = Convert.ToDateTime(dr["TrainingDate"]).ToString("dd-MM-yyyy");
                    // Add other fields as needed
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching training details: " + e.Message);
            }

            return training;
        }

        public long UpdateMailSentCount(long? empCode, long trainingId)
        {
            long result = 0;

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {
                    new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = trainingId },
                    new SqlParameter { ParameterName = "@empCode", SqlDbType = SqlDbType.BigInt, Value = empCode },

                };

                result = Convert.ToInt64(conn.ExecuteScalar("[SP_UpdateMailSentCount]", lstParam));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error executing stored procedure: " + ex.Message);
            }

            return result;
        }


        public List<Achivers> GetAchiverDetails(int AchiversCategory)
        {
            List<Achivers> achivers = new List<Achivers>();

            try
            {
                List<SqlParameter> lstParam = new List<SqlParameter>
                {                 
                    new SqlParameter("@AchiversCategory", SqlDbType.Int) { Value = AchiversCategory }
                };

                var dt = conn.ExecuteReader("GetActiveAchivers", lstParam);

                if (dt.Rows.Count > 0)
                {
                    //DataRow dr = dt.Rows[0];
                    

                    foreach(DataRow dr in dt.Rows)
                    {
                        Achivers achiver = new Achivers();
                        achiver.id = dr["id"] != DBNull.Value ? Convert.ToInt32(dr["id"]) : 0;
                        achiver.Achiver = dr["AchiverName"] != DBNull.Value ? dr["AchiverName"].ToString() : "";
                        achiver.TextLine1 = dr["TitleLine1"] != DBNull.Value ? dr["TitleLine1"].ToString() : "";
                        achiver.TextLine2 = dr["TitleLine2"] != DBNull.Value ? dr["TitleLine2"].ToString() : "";
                        achiver.AchiverCatergory = dr["PageCategory"] != DBNull.Value ? Convert.ToInt32(dr["PageCategory"]) : 0;

                        achiver.CreatedBy = dr["CreatedBy"] != DBNull.Value ? dr["CreatedBy"].ToString() : "";
                        achiver.CreatedOn = dr["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(dr["CreatedAt"]).ToString("dd-MM-yyyy") : "";

                        achiver.UpdatedBy = dr.Table.Columns.Contains("UpdatedBy") && dr["UpdatedBy"] != DBNull.Value
                                            ? dr["UpdatedBy"].ToString()
                                            : "";

                        achiver.UpdatedOn = dr.Table.Columns.Contains("UpdatedOn") && dr["UpdatedOn"] != DBNull.Value
                                            ? Convert.ToDateTime(dr["UpdatedOn"]).ToString("dd-MM-yyyy")
                                            : "";
                        achivers.Add(achiver);
                    }

                    
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error fetching achivers details: " + e.Message);
            }

            return achivers;
        }

    }
}