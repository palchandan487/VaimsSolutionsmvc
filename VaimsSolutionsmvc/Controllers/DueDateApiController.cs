using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;
using System.Data.Entity;

namespace VaimsSolutionsmvc.Controllers
{
    public class DueDateApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<DueDate1> rslist = new List<DueDate1>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            rslist = db.Database.SqlQuery<DueDate1>("select id,fy,servicecategory,servicename,periodname,date_format(duedate,'%d-%M-%Y') as duedate from duedate where convert(duedate,date)>='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'  limit 10 ").ToList();
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}
public class DueDate1
{
    public int id { get; set; }
    public string fy { get; set; }
    public string servicecategory { get; set; }
    public string servicename { get; set; }
    public string periodname { get; set; }
    public string duedate { get; set; }
}
