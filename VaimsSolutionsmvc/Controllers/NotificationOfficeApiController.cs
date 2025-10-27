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
    public class NotificationOfficeApiController : ApiController
    {
     
        public HttpResponseMessage Post([FromBody] NotificationOffice value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<clientdocument> rslist = new List<clientdocument>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "';");
                con.Open();
                MySqlCommand cmd = new MySqlCommand("update users set notificationtokenaccess='" + value.notificationtoken + "' where userid='" + value.userid + "' ", con);
                int t = cmd.ExecuteNonQuery();

                con.Close();
                if (t > 0)
                    httpcode = HttpStatusCode.OK;
            }
            return Request.CreateResponse(httpcode);
        }

        public HttpResponseMessage get(string vaofficeid, string userid, string tokenaccess)
        {

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportNotification> rslist = new List<ReportNotification>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";

                if (!string.IsNullOrEmpty(tokenaccess))
                {
                    using (DatabaseContext db = new DatabaseContext(constring))
                    {
                        rslist = db.Database.SqlQuery<ReportNotification>("select id,title,description,date_format(created_date,'%d-%M-%Y') as date from usernotifications order by id desc").ToList();
                    }
                }
            }

            return Request.CreateResponse(httpcode, rslist);
        }
    }

}