using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace VaimsSolutionsmvc.Controllers
{
    public class LeaveApiController : ApiController
    {
        // GET api/<controller>
        DatabaseContext db = new DatabaseContext();
        public void Get()
        {
        }

        public HttpResponseMessage Get(string vaofficeid,int userid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            List<EmployeeLeave> rslist = new List<EmployeeLeave>();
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

                            var sql = "select id,employeeid,Convert(datefrom,date) as datefrom,convert(dateto,date) as dateto,leavetype,approvalstatus,remarks,convert(created_date,date) as created_date from employeeleave where employeeid='" + wlid.employeeid + "' ";
                            rslist = db.Database.SqlQuery<EmployeeLeave>(sql).ToList();
                        }
                    }
                } 
            }
            return Request.CreateResponse(HttpStatusCode.OK,rslist);
        }

        // POST api/<controller>
        public HttpResponseMessage Post([FromBody] EmployeeLeave value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            string id = "";
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                int clid = 0;
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(value.tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == value.userid && a.tokenaccess == value.tokenaccess);
                        if (wlid != null)
                        {
                            clid =(int) wlid.employeeid;
                            if (clid > 0)
                            {
                                var rs2 = db.employeeleave.FirstOrDefault(a => a.employeeid == clid && DbFunctions.TruncateTime(a.datefrom)>=DbFunctions.TruncateTime(value.datefrom) && DbFunctions.TruncateTime(a.dateto) <= DbFunctions.TruncateTime(value.dateto));
                                if (rs2 == null)
                                {
                                    value.approvalstatus = "Pending";
                                    db.employeeleave.Add(value);
                                    db.SaveChanges();
                                    id = value.id.ToString();
                                }
                            }
                        }
                    }
                }
            }
            //-------------------------------------------------Push Notification---------------------------------------------------
            //string api;
            //api = "https://exp.host/--/api/v2/push/send";
            //var tk = db.employee.Where(a => a.isadmin == "Yes").ToList();
            //foreach (var item in tk)
            //{
            //    if (item.token != null)
            //    {
            //        var emp = db.employee.FirstOrDefault(a => a.mobile == value.mobile);
            //        using (var client = new WebClient())
            //        {
            //            var values = new NameValueCollection
            //            {
            //                { "to", item.token },
            //                { "sound", "default" },
            //                { "title","Leave Notification" },
            //                { "body","Name:"+emp.name+ "\nLeave Type:"+value.leavetype+"\nFrom Date:"+value.datefrom+"\nTo Date:"+value.dateto+"\nRemarks:"+value.remarks },
            //            };
            //            var result = client.UploadValues(api, values);
            //        }
            //    }
            //}
            //-------------------------------------------------End Push Notification---------------------------------------------------

            string sw1 = "{ 'id' + ':'+ " + id + "}";
            return Request.CreateResponse(HttpStatusCode.OK, JsonConvert.DeserializeObject(sw1));
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
    }
}