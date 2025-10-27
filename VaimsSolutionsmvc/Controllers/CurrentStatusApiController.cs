using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;

namespace VaimsSolutionsmvc.Controllers
{
    public class CurrentStatusApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportUserstatus> rslist = new List<ReportUserstatus>();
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
                            string sql = "select userstatus.*,users.username,(case when userstatus.status='Idle' then '#E7505A' when userstatus.status='Working' then '#3598DC' when userstatus.status='Tea Break' then '#C49F47' when userstatus.status = 'Lunch Break' then '#8E44AD' when userstatus.status='Meeting' then '#32C5D2' when userstatus.status='Task Done' then '#C5FFC5' else '#FFFFCA' end) as color from userstatus,(select userid,max(id) as id from userstatus where convert(date,date)='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "' group by userid) max_user,users where userstatus.userid=max_user.userid and userstatus.id=max_user.id and convert(date,date)='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "' and users.userid=userstatus.userid  and sessionid is not null";
                            rslist = db.Database.SqlQuery<ReportUserstatus>(sql).ToList();
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}
public class ReportUserstatus
{
    public int id { get; set; }
    public string clientname { get; set; }
    public string color { get; set; }
    public string financialyear { get; set; }
    public string servicecategory { get; set; }
    public string servicename { get; set; }
    public string period { get; set; }
    public string status { get; set; }
    public DateTime date { get; set; }
    public string username { get; set; }
}
