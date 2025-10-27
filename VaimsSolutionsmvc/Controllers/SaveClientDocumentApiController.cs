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
    public class SaveClientDocumentApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] clientdocument value)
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

                if (value.image != null)
                {
                    var data = value.image.Substring(0, 5);
                    string ext = "";
                    if (data.ToUpper() == "/9J/4")
                        ext = ".jpg";
                    else if (data.ToUpper() == "JVBER")
                        ext = ".pdf";
                    else if (data.ToUpper() == "IVBOR")
                        ext = ".png";
                    
                    //String path = HttpContext.Current.Server.MapPath("~/uploads/appclientupload"); //Path
                    String path= "C:/inetpub/vhosts/vaoffice.in/"+ rs.FirstOrDefault().domainname +"/uploadocument/servicedocument/";
                    string imageName = DateTime.Now.ToString("yyyyMMddHHmmssfff")+ext;
                    //set the image path

                    string imgPath = Path.Combine(path, imageName);

                    value.image = value.image.Replace(" ", "+");
                    value.image = value.image.Replace("\"", "");

                    byte[] imageBytes = Convert.FromBase64String(value.image);
                    File.WriteAllBytes(imgPath, imageBytes);

                    value.image = imageName;
                }
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                string clid = "",name="";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(value.tokenaccess))
                    {
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == value.clientuserid && a.tokenaccess == value.tokenaccess);
                        if (wlid != null)
                        {
                            clid = wlid.id.ToString();
                            name = wlid.fullname;
                        }
                    }
                }

                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "';");
                con.Open();
                MySqlCommand cmd = new MySqlCommand("insert into client_document(clientid,documentname,image,uploadedby,created_date) values('" + clid + "','" + value.documentname + "','" + value.image + "','By Client','" + DateTime.Now.ToString("yyyy/MM/dd HH:mm") + "') ", con);
                int t = cmd.ExecuteNonQuery();

                string msg =name+"-"+clid+" uploaded the document of "+ value.documentname;
                MySqlCommand cmd1 = new MySqlCommand("insert into notification(name,date) values('" + msg + "','" + DateTime.Now.ToString("yyyy/MM/dd HH:mm") + "') ", con);
                cmd1.ExecuteNonQuery();

                con.Close();
                if (t > 0)
                    httpcode = HttpStatusCode.OK;
            }

            return Request.CreateResponse(httpcode);
        }

    }

}