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
    public class HomeOfficeApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid,string tokenaccess,int usertype)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportDueDate> duedate = new List<ReportDueDate>();
            int pendingjobs = 0,wipjobs=0;
            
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
                            int? empid = 0;
                            //var condition = "";
                            string sql3 = "select id,fy,servicecategory,servicename,periodname, date_format(duedate,'%d-%M-%Y') as duedate from duedate where duedate > curdate() limit 3";

                            if (usertype == 0)
                            {
                                empid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess).employeeid;
                                // condition = " and employeeid = '" + empid + "'";
                                pendingjobs = db.jobs.Where(a => a.status == "Pending" && a.employeeid == empid).ToList().Count();
                                wipjobs = db.jobs.Where(a => a.status == "In Progress" && a.employeeid == empid).ToList().Count();
                            }
                            else
                            {
                                pendingjobs = db.jobs.Where(a => a.status == "Pending").ToList().Count();
                                wipjobs = db.jobs.Where(a => a.status == "In Progress").ToList().Count();
                                duedate = db.Database.SqlQuery<ReportDueDate>(sql3).ToList();
                            }
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
           var result = new {data1 =  pendingjobs,data2 = wipjobs, data3 = duedate };
            return Request.CreateResponse(httpcode, result);
        }
    }
}
public class ReportDueDate
{
    public int id { get; set; }
    public string fy { get; set; }
    public string servicecategory { get; set; }
    public string servicename { get; set; }
    public string periodname { get; set; }
    public string duedate { get; set; }
    
}
