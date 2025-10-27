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
    public class JobsApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid,int usertype, string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportJobs> rslist = new List<ReportJobs>();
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
                            if (usertype == 1)
                            {
                                rslist = db.Database.SqlQuery<ReportJobs>("select jobs.id,jobs.job,jobs.clientid,jobs.servicecategory,jobs.servicetype,jobs.employeeid,jobs.finacialyear,jobs.priority,jobs.remarks,jobs.period,date_format(startdate,'%d-%M-%Y') as startdate,date_format(duedate,'%d-%M-%Y') as duedate,jobs.status,client.clientgroup,client.fullname,case when jobs.status='Pending' then '#FFD9FF' when jobs.status='In Progress' then '#FFFFCA' when jobs.status='On Hold' then '#FFBFBF' end as color from jobs,client where jobs.clientid=client.id and (jobs.status!='Done' and jobs.status!='Not To Do') order by jobs.finacialyear desc ").ToList();
                            }
                            else
                            {
                                var empid = db.Database.SqlQuery<int?>("select employeeid from users where userid=" + userid + " and tokenaccess='" + tokenaccess + "' ").FirstOrDefault();
                                if (empid > 0)
                                    rslist = db.Database.SqlQuery<ReportJobs>("select jobs.id,jobs.job,jobs.clientid,jobs.servicecategory,jobs.servicetype,jobs.employeeid,jobs.finacialyear,jobs.priority,jobs.remarks,jobs.period,date_format(startdate,'%d-%M-%Y') as startdate,date_format(duedate,'%d-%M-%Y') as duedate,jobs.status,client.clientgroup,client.fullname,case when jobs.status='Pending' then '#FFD9FF' when jobs.status='In Progress' then '#FFFFCA' when jobs.status='On Hold' then '#FFBFBF' end as color from jobs,client where jobs.clientid=client.id and (jobs.status!='Done' and jobs.status!='Not To Do') and jobs.employeeid=" + empid + "  order by jobs.finacialyear desc ").ToList();
                            }
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
        [HttpPost]
        public HttpResponseMessage Post([FromBody] Jobs value)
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
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(value.tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == value.userid && a.tokenaccess == value.tokenaccess);
                        if (wlid != null)
                        {
                            var fy = db.financialyear.FirstOrDefault(a => a.isdefault==true).sesion;
                            MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "'");
                            con.Open();
                            if (value.jobtype == "Quick Job")
                            {
                                //  MySqlCommand cmd = new MySqlCommand("insert into jobs(clientid,employeeid,remarks,job,servicecategory,servicetype,finacialyear,priority,period,startdate,duedate,userid,created_date,status) values(" + value.clientid + "," + value.employeeid + ",'" + value.remarks + "','Quick Job','Other','Quick Jobs','" + fy + "','Normal','ONE TIME','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'," + value.userid + ",'" + DateTime.Today.Date.ToString("yyyy/MM/dd HH:mm") + "','Pending') ", con);
                                //  cmd.ExecuteNonQuery();
                                Jobs model = new Jobs();
                                model.userid = value.userid;
                                model.clientid = value.clientid;
                                model.status = "Pending";
                                model.billed = "Unbilled";
                                model.employeeid = value.employeeid;
                                model.startdate = DateTime.Now;
                                model.duedate = DateTime.Now;
                                model.remarks = value.remarks;
                                model.servicecategory = "Other";
                                model.servicetype = "Quick Jobs";
                                model.finacialyear = db.financialyear.FirstOrDefault(a => a.isdefault == true).sesion;
                                model.period = "ONE TIME";
                                model.job = "Quick Job";
                                model.ismyday = "Yes";
                                model.priority = value.priority;
                                model.isimportant = value.isimportant;
                                db.jobs.Add(model);
                                db.SaveChanges();
                                int lid = model.id;

                                var rs5 = db.servicetypetask.Where(a => a.servicetypename == "Quick Jobs").ToList();
                                ClientJobs cj = new ClientJobs();
                                foreach (var item in rs5)
                                {
                                    cj.clientid =Convert.ToInt32(value.clientid);
                                    cj.jobid = lid;
                                    cj.servicecategory = "Other";
                                    cj.servicetypename = "Quick Jobs";
                                    cj.task = item.task;
                                    cj.status = "Pending";
                                    cj.sequence = item.sequence;
                                    cj.userid = value.userid;
                                    db.clientjobs.Add(cj);
                                    db.SaveChanges();
                                }

                            }
                            if (value.jobtype == "General Work")
                            {
                                if (value.clientid > 0)
                                {
                                    //MySqlCommand cmd = new MySqlCommand("insert into jobs(clientid,employeeid,remarks,job,servicecategory,servicetype,finacialyear,priority,period,startdate,duedate,userid,created_date,status) values(" + value.clientid + "," + value.employeeid + ",'" + value.remarks + "','General Work','Other','General Work','" + fy + "','Normal','ONE TIME','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'," + value.userid + ",'" + DateTime.Today.Date.ToString("yyyy/MM/dd HH:mm") + "','Pending') ", con);
                                    //cmd.ExecuteNonQuery();
                                    Jobs model = new Jobs();
                                    model.userid = value.userid;
                                    model.status = "Pending";
                                    model.billed = "Unbilled";
                                    model.employeeid = value.employeeid;
                                    model.startdate = DateTime.Now;
                                    model.duedate = DateTime.Now;
                                    model.remarks = value.remarks;
                                    model.servicecategory = "Other";
                                    model.servicetype = "General Work";
                                    model.finacialyear = db.financialyear.FirstOrDefault(a => a.isdefault == true).sesion;
                                    model.period = "ONE TIME";
                                    model.job = "General Work";
                                    model.ismyday = "Yes";
                                    model.priority = value.priority;
                                    model.isimportant = value.isimportant;
                                    model.clientid = value.clientid;
                                    db.jobs.Add(model);
                                    db.SaveChanges();
                                    int lid = model.id;

                                    var rs5 = db.servicetypetask.Where(a => a.servicetypename == "General Work").ToList();
                                    ClientJobs cj = new ClientJobs();
                                    foreach (var item in rs5)
                                    {
                                        cj.clientid = value.clientid;
                                        cj.jobid = lid;
                                        cj.servicecategory = "Other";
                                        cj.servicetypename = "General Work";
                                        cj.task = item.task;
                                        cj.status = "Pending";
                                        cj.sequence = item.sequence;
                                        cj.userid = value.userid;
                                        db.clientjobs.Add(cj);
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    var cq = db.client.FirstOrDefault(a => a.fullname == "GENERAL WORK");
                                    if (cq != null)
                                    {
                                        //MySqlCommand cmd = new MySqlCommand("insert into jobs(clientid,employeeid,remarks,job,servicecategory,servicetype,finacialyear,priority,period,startdate,duedate,userid,created_date,status) values(" + cq.id + "," + value.employeeid + ",'" + value.remarks + "','General Work','Other','General Work','" + fy + "','Normal','ONE TIME','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "','" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'," + value.userid + ",'" + DateTime.Today.Date.ToString("yyyy/MM/dd HH:mm") + "','Pending') ", con);
                                        //cmd.ExecuteNonQuery();
                                        Jobs model = new Jobs();
                                        model.userid = value.userid;
                                        model.status = "Pending";
                                        model.billed = "Unbilled";
                                        model.employeeid = value.employeeid;
                                        model.startdate = DateTime.Now;
                                        model.duedate = DateTime.Now;
                                        model.remarks = value.remarks;
                                        model.servicecategory = "Other";
                                        model.servicetype = "General Work";
                                        model.finacialyear = db.financialyear.FirstOrDefault(a => a.isdefault == true).sesion;
                                        model.period = "ONE TIME";
                                        model.job = "General Work";
                                        model.ismyday = "Yes";
                                        model.priority = value.priority;
                                        model.isimportant = value.isimportant;
                                        model.clientid = cq.id;
                                        db.jobs.Add(model);
                                        db.SaveChanges();
                                        int lid = model.id;

                                        var rs5 = db.servicetypetask.Where(a => a.servicetypename == "General Work").ToList();
                                        ClientJobs cj = new ClientJobs();
                                        foreach (var item in rs5)
                                        {
                                            cj.clientid = cq.id;
                                            cj.jobid = lid;
                                            cj.servicecategory = "Other";
                                            cj.servicetypename = "General Work";
                                            cj.task = item.task;
                                            cj.status = "Pending";
                                            cj.sequence = item.sequence;
                                            cj.userid = value.userid;
                                            db.clientjobs.Add(cj);
                                            db.SaveChanges();
                                        }
                                    }
                                }
                            }
                            con.Close();
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }
            }
           
            //string sw1 = "{" + "error" + ":" + "false" + "," + "vaofficeid" + ":'" + value.vaofficeid + "'," + "clientuserid" + ":'" + id + "'," + "tokenaccess" + ":'" + taccess + "'," + "firstname" + ":'" + firstname + "'}";
            return Request.CreateResponse(httpcode);
        }
        [HttpGet]
        [Route("api/JobsApi/PublishedJob")]
        public HttpResponseMessage PublishedApi(string vaofficeid, string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportJobs> rslist = new List<ReportJobs>();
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
                    if (!string.IsNullOrEmpty(tokenaccess) && !string.IsNullOrEmpty(clientuserid))
                    {
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == clientuserid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            rslist = db.Database.SqlQuery<ReportJobs>("select jobs.id,jobs.job,jobs.clientid,jobs.servicecategory,jobs.servicetype,jobs.employeeid,jobs.finacialyear,jobs.priority,jobs.remarks,jobs.period,date_format(startdate,'%d-%M-%Y') as startdate,date_format(duedate,'%d-%M-%Y') as duedate,jobs.status,client.clientgroup,client.fullname,case when jobs.status='Pending' then '#FFD9FF' when jobs.status='In Progress' then '#FFFFCA' when jobs.status='On Hold' then '#FFBFBF' end as color from jobs,client where jobs.clientid=" + wlid.id + " and jobs.published='true' and jobs.clientid=client.id and (jobs.status!='Done' and jobs.status!='Not To Do') order by jobs.finacialyear desc").ToList();
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}
