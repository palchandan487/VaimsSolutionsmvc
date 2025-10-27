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
    public class PreJobsApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] PreJobs value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            //string subdomain = rs.FirstOrDefault().subdomain;
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            string clid = "";
            int id = 0;
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
               
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(value.tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == value.userid && a.tokenaccess == value.tokenaccess);
                        if (wlid != null)
                        {
                            clid = wlid.userid.ToString();

                            PreJobs pjobs = new PreJobs();
                            pjobs.title = value.title;
                            pjobs.details = value.details;
                            pjobs.startdate = value.startdate;
                            pjobs.status = "Pre Jobs";
                            pjobs.isimportant = value.isimportant;
                            pjobs.priority = value.priority;
                            pjobs.userid = value.userid;
                            db.prejobs.Add(pjobs);
                            db.SaveChanges();
                            id = pjobs.id;
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }
                //if (clid != "")
                //{
                //    MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "'");
                //    con.Open();
                //    MySqlCommand cmd = new MySqlCommand("insert into prejobs(title,details,startdate,status,userid,created_date) values('" + value.title + "','" + value.details + "','" + value.startdate + "','Pre Jobs','" + value.userid + "','" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "') ", con);
                //    cmd.ExecuteNonQuery();
                //    con.Close();
                //    httpcode = HttpStatusCode.OK;
               // }
            }

            string sw1 = "{" + "ID" + ":" + id + "}";
            return Request.CreateResponse(httpcode,JsonConvert.DeserializeObject(sw1));
        }
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid, string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportPreJobs> rslist = new List<ReportPreJobs>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            rslist = db.Database.SqlQuery<ReportPreJobs>("select id,title,details,date_format(startdate,'%d-%M-%Y') as startdate,date_format(created_date,'%d-%M-%Y') as created_date,userid,status,jobid from prejobs where jobid is null ").ToList();
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
        
        [Route("api/PreJobsApi/Delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(string vaofficeid,int userid,int id,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            PreJobs ex = db.prejobs.Find(id);
                            db.prejobs.Remove(ex);
                            db.SaveChanges();
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode);
        }
    }
}