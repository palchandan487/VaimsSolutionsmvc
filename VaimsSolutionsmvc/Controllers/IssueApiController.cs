using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class IssueApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] Issue value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            //string subdomain = rs.FirstOrDefault().subdomain;
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                if (value.file != null)
                {
                    var data = value.file.Substring(0, 5);
                    string ext = "";
                    if (data.ToUpper() == "/9J/4")
                        ext = ".jpg";
                    else if (data.ToUpper() == "JVBER")
                        ext = ".pdf";
                    else if (data.ToUpper() == "IVBOR")
                        ext = ".png";

                    String path = HttpContext.Current.Server.MapPath("~/uploads/issueupload"); //Path
                    //String path= "C:/inetpub/vhosts/vaoffice.in/vaimsadvisors.vaoffice.in/uploadocument/appclientupload/";
                    string imageName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + ext;
                    //set the image path

                    string imgPath = Path.Combine(path, imageName);

                    value.file = value.file.Replace(" ", "+");
                    value.file = value.file.Replace("\"", "");

                    byte[] imageBytes = Convert.FromBase64String(value.file);
                    File.WriteAllBytes(imgPath, imageBytes);

                    value.file = imageName;
                }
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                string clid = "";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(value.tokenaccess))
                    {
                        if (value.usertype == "Client")
                        {
                            var wlid = db.client.FirstOrDefault(a => a.clientuserid == value.clientuserid);
                            if (wlid != null)
                            {
                                clid = wlid.id.ToString();
                            }
                        }
                        if (value.usertype == "Office")
                        {
                            int usid = Convert.ToInt32(value.clientuserid);
                            var wlid = db.user.FirstOrDefault(a => a.userid == usid);
                            if (wlid != null)
                            {
                                clid = wlid.userid.ToString();
                            }
                        }
                    }
                }

                Issue rs2 = new Issue();
                if (value.usertype == "Client")
                {
                    rs2.clientid = Convert.ToInt32(clid);
                }
                if(value.usertype=="Office")
                {
                    rs2.userid = Convert.ToInt32(clid);
                }
                rs2.vaofficeid = value.vaofficeid;
                rs2.issue = value.issue;
                rs2.file = value.file;
                rs2.usertype = value.usertype;
                db1.issue.Add(rs2);
                db1.SaveChanges();
                int t = rs2.id;
                if (t > 0)
                    httpcode = HttpStatusCode.OK;
            }

            return Request.CreateResponse(httpcode);
        }

    }

}