using ESGLP.DAL;
using ESGLP.Models;
using System;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web.Mvc;

namespace ESGLP.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index(bool isDiffUser = false, string DomainId = "")
        {
            UserInfo userInfo = new UserInfo();
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            if (!string.IsNullOrEmpty(DomainId))
            {
                //DomainId=Utility.ConvertFromBase64String(DomainId);               
                userInfo.DomainID = DomainId;
                userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                return ValidateUser(userInfo);
            }
            else if (!isDiffUser)
            {
                DomainId = getUser();
                if (!string.IsNullOrEmpty(DomainId))
                {
                    userInfo.DomainID = DomainId;
                    userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                    return ValidateUser(userInfo);
                }
            }
            return View(userInfo);
        }

        private UserInfo ValidateADUser(string DomainId, string Password)
        {
            UserInfo _user = new UserInfo();
            // validate AD authentication
            DirectoryEntry entry = new DirectoryEntry(ConfigurationManager.AppSettings["LDAPPath"].ToString());
            if (ConfigurationManager.AppSettings["MasterPwd"].ToString().Equals(Password))
            {
                entry.Username = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                entry.Password = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
            }
            else
            {
                entry.Username = DomainId;
                entry.Password = Password;
            }

            //Search for account name
            string strSearch = "(samaccountname=" + DomainId.Trim().ToLower() + ")";
            DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

            //Find the user data
            SearchResult srResult = dsSystem.FindOne();
            _user.DomainID = DomainId;
            _user.EmailId = (srResult.Properties["mail"][0].ToString() == string.Empty ? "" : srResult.Properties["mail"][0].ToString());
            _user.Name = (srResult.Properties["displayName"][0].ToString() == string.Empty ? "" : srResult.Properties["displayName"][0].ToString());
            if (srResult.Properties.Contains("title"))
                _user.Designation = (srResult.Properties["title"][0].ToString() == string.Empty ? "" : srResult.Properties["title"][0].ToString());
            if (srResult.Properties.Contains("manager"))
                _user.Manager = (srResult.Properties["manager"][0].ToString() == string.Empty ? "" : srResult.Properties["manager"][0].ToString().Split(',')[0].Trim().Replace("CN=", ""));
            if (srResult.Properties.Contains("department"))
                _user.Department = (srResult.Properties["department"][0].ToString() == string.Empty ? "" : srResult.Properties["department"][0].ToString());
            if (srResult.Properties.Contains("mobile"))
                _user.Mobile = (srResult.Properties["mobile"][0].ToString() == string.Empty ? "" : srResult.Properties["mobile"][0].ToString());
            if (srResult.Properties.Contains("employeeid"))
                _user.EmpCode = (srResult.Properties["employeeid"][0].ToString() == string.Empty ? "" : srResult.Properties["employeeid"][0].ToString());
            if (srResult.Properties.Contains("telephonenumber"))
                _user.Telephone = (srResult.Properties["telephonenumber"][0].ToString() == string.Empty ? "" : srResult.Properties["telephonenumber"][0].ToString());
            if (srResult.Properties.Contains("employeetype"))
                _user.Grade = (srResult.Properties["employeetype"][0].ToString() == string.Empty ? "" : srResult.Properties["employeetype"][0].ToString());
            if (srResult.Properties.Contains("physicalDeliveryOfficeName"))
                _user.location = (srResult.Properties["physicalDeliveryOfficeName"][0].ToString() == string.Empty ? "" : srResult.Properties["physicalDeliveryOfficeName"][0].ToString());
            return _user;
        }

        public ActionResult LogOut()
        {
            Session["__UserInfo"] = "";
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public ActionResult ValidateUser(UserInfo userInfo)
        {
            ClsResponse response = new ClsResponse();
            try
            {
                string AdUserName = string.Empty, AdPWD = string.Empty;
                string MasterPWD = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                // string SpocPWD = ConfigurationManager.AppSettings["SpocPWD"].ToString();//SpocPWD

                if (MasterPWD == userInfo.Password)
                {
                    AdUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    AdPWD = ConfigurationManager.AppSettings["LDAPPassword"].ToString();
                }
                else
                {
                    AdUserName = userInfo.DomainID;
                    AdPWD = userInfo.Password;
                }
                string domainAndUsername = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
                entry.AuthenticationType = AuthenticationTypes.Secure;
                entry.Username = AdUserName;
                entry.Password = AdPWD;

                //Search for account name
                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + userInfo.DomainID;
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);
                SearchResult srSystem = dsSystem.FindOne();
                if (srSystem == null)
                {
                    throw new Exception("Cannot find user in Active Directory.");
                }

                ResultPropertyValueCollection logon = srSystem.Properties["samaccountname"];
                ResultPropertyValueCollection logonemail = srSystem.Properties["mail"];
                ResultPropertyValueCollection logonname = srSystem.Properties["CN"];
                ResultPropertyValueCollection logondept = srSystem.Properties["Department"];
                ResultPropertyValueCollection EmpID = srSystem.Properties["EmployeeID"];
                ResultPropertyValueCollection PhoneNo = srSystem.Properties["telephonenumber"];
                ResultPropertyValueCollection Company = srSystem.Properties["company"];
                ResultPropertyValueCollection Title = srSystem.Properties["title"];


                if (logondept.Count > 0)
                    userInfo.Department = logondept[0].ToString();

                if (logonname.Count > 0)
                    userInfo.Name = logonname[0].ToString();

                if (logonemail.Count > 0)
                    userInfo.EmailId = logonemail[0].ToString();

                if (EmpID.Count > 0)
                    userInfo.EmpCode = EmpID[0].ToString();

                if (PhoneNo.Count > 0)
                    userInfo.Telephone = PhoneNo[0].ToString();

                if (Company.Count > 0)
                    userInfo.Company = Company[0].ToString();

                if (Title.Count > 0)
                    userInfo.Title = Title[0].ToString();

                // Get Employee Role

                UserDAL objUser = new UserDAL();
                string mDomainID = userInfo.DomainID.Trim().ToLower();

                //string roleid = objUser.GetEmpRoleID(mDomainID);
                //string userid = objUser.GetUserID(mDomainID);

                string mRedirctPath = string.Empty;

                //userInfo.RoleId = roleid;
                //userInfo.userId = userid;
                userInfo.Type = "0";

                //userInfo.IsLEGAL = objUser.CheckIsLEGAL(mDomainID);
                //userInfo.IsLEGAL = objUser.CheckISLEGAL(mDomainID);
                //userInfo.IsLEGAL_HOD = objUser.CheckIsLEGAL_HOD(mDomainID);

                UserInfo userid = objUser.GetAdmin(userInfo.DomainID);
                userInfo.IsAdmin = userid.IsAdmin;
                Session["__userDetails"] = userInfo;

                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);
                HttpContext.User = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);

                return RedirectToAction("FlashScreen", "Home");
            }
            catch (Exception e)
            {
                
                response.IsWarn = true;
                response.Msg = "Invalid username or password !!";
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }
        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            try
            {
                var user = HttpContext.User.Identity as WindowsIdentity;
                if (user != null && user.Name != "")
                {
                    var arr = user.Name.Split('\\');
                    if (arr.Length > 0)
                    {
                        DomainID = arr[1];
                    }
                    else
                    {
                        DomainID = arr[0];
                    }
                }
                return DomainID;
            }
            catch (Exception ex)
            {
               
                throw;
            }
        }
    }
}