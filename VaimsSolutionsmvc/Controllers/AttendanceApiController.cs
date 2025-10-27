using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace VaimsSolutionsmvc.Controllers
{
    public class AttendanceApiController : ApiController
    {
        // GET api/<controller>
        DatabaseContext db = new DatabaseContext();
        public void Get()
        {
            //int month = DateTime.Today.Month;
            //int monthdays = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            ////string sql = "select day(intime), time(intime), time(outtime) from attendance where month(intime)=" + month + " order by intime";

            //List<ReportAttendanceMobile> am = new List<ReportAttendanceMobile>();
            //for(int a=1;a<=monthdays;a++)
            //{
            //    string sql = "select day(intime) as day, time(intime) as intime, time(outtime) as outtime from attendance where month(intime)=" + month + " and day(intime)=" + a + " order by intime";
            //    var ts = db.Database.SqlQuery<ReportAttendanceMobile>(sql).ToList();
            //    am.Add(new ReportAttendanceMobile
            //    {
            //        days = a,
            //        intime = ts.Count()>0?ts.FirstOrDefault().intime:"",
            //        outtime =ts.Count()>0?ts.FirstOrDefault().outtime:"",
            //        status = ts.Count()>0?"Present": "Absent"
            //    });
            //}
           // return Request.CreateResponse(HttpStatusCode.OK, ss);
        }

        // GET api/<controller>/5
        public HttpResponseMessage Get(string vaofficeid, int userid, string tokenaccess)
        {
            int month = DateTime.Today.Month;
            // int monthdays = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            //string sql = "select day(intime), time(intime), time(outtime) from attendance where month(intime)=" + month + " order by intime";
            List<ReportAttendanceMobile> am = new List<ReportAttendanceMobile>();

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";

                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess);
                        if (wlid.employeeid > 0)
                        {
                            int clid =(int) wlid.employeeid;
                            if (clid > 0)
                            {
                                for (int a = 1; a <= DateTime.Today.Day; a++)
                                {
                                    string sql = "select day(intime) as day,time(intime) as intime, time(outtime) as outtime,locationin,locationout from attendance where month(intime)=" + month + " and day(intime)=" + a + " and employeeid=" + clid + " order by intime";
                                    var ts = db.Database.SqlQuery<ReportAttendanceMobile>(sql).ToList();

                                    string intime = ts.Count() > 0 ? ts.FirstOrDefault().intime : "";
                                    string outime = ts.Count() > 0 ? ts.FirstOrDefault().outtime : "";
                                    string status = ts.Count() > 0 ? "Present" : "Absent";

                                    string locin = "", locout = "";
                                    var se= ts.FirstOrDefault();
                                    if (se != null)
                                    {
                                        locin = se.locationin;
                                        locout = se.locationout;
                                    }
                                    am.Add(new ReportAttendanceMobile
                                    {
                                        days = a,
                                        intime = intime,
                                        outtime = outime,
                                        status = status,
                                        locationin=locin,
                                        locationout=locout
                                    });
                                }
                            }
                        }
                    }
                }
            }
            return Request.CreateResponse(HttpStatusCode.OK, am);
        }

        [Route("api/AttendanceApi/Today")]
        [HttpGet]
        public HttpResponseMessage Today(string vaofficeid, int userid, string tokenaccess)
        {
            int month = DateTime.Today.Month;
            int day = DateTime.Today.Day;
            int yr = DateTime.Today.Year;
            // int monthdays = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            //string sql = "select day(intime), time(intime), time(outtime) from attendance where month(intime)=" + month + " order by intime";
            List<ReportTodayAttendance> am = new List<ReportTodayAttendance>();

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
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
                            string sql = "select employeeid,time(intime) as intime, time(outtime) as outtime,locationin,locationout,'' as employeename  from attendance where month(intime)=" + month + " and day(intime)=" + day + " and year(intime)=" + yr + " and employeeid>0 order by intime";
                            var ts = db.Database.SqlQuery<ReportTodayAttendance>(sql).ToList();
                            foreach(var item in ts)
                            {
                                var emp = db.employee.FirstOrDefault(a => a.id == item.employeeid).name;
                                am.Add(new ReportTodayAttendance
                                {
                                    employeeid=item.employeeid,
                                    employeename=emp,
                                    intime = item.intime,
                                    outtime = item.outtime,
                                    locationin=item.locationin,
                                    locationout=item.locationout
                                });
                            }
                        }
                    }
                }
            }
            return Request.CreateResponse(HttpStatusCode.OK, am);
        }

        [HttpGet]
        [Route("api/AttendanceApi/checkinstatus")]
        public HttpResponseMessage checkinstatus(string vaofficeid,int userid,string tokenaccess)
        {
            //HttpStatusCode httpcode = HttpStatusCode.NotFound;
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            int intime = 0,outtime = 0;
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";

                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.userid == userid && a.tokenaccess == tokenaccess);
                        int clid =(int) wlid.employeeid;

                        var ts = db.attendance.FirstOrDefault(a => a.employeeid == clid && DbFunctions.TruncateTime(a.intime) == DbFunctions.TruncateTime(DateTime.Today.Date));
                        
                        if (ts != null)
                        {
                            intime = 1;
                        }

                        var ts1 = db.attendance.FirstOrDefault(a => a.employeeid == clid && DbFunctions.TruncateTime(a.outtime) == DbFunctions.TruncateTime(DateTime.Today.Date));
                        if (ts1 != null)
                            outtime = 1;

                    }
                }
            }
            string sw1 = "{" + "error" + ":" + "false" + "," + "intime" + ":" + intime + "," + "outtime" + ":" + outtime + "}";
            return Request.CreateResponse(HttpStatusCode.OK, JsonConvert.DeserializeObject(sw1));
        }
       
        public HttpResponseMessage Post([FromBody] Attendance value)
        {
            string sw1="";
            int id = 0;
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            int clid = 0;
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
                            clid =(int)wlid.employeeid;
                            var ms = db.attendance.FirstOrDefault(a => a.employeeid == clid && DbFunctions.TruncateTime(a.date) == DbFunctions.TruncateTime(DateTime.Today.Date));
                            if (ms == null)
                            {
                                if (value.photo != null)
                                {
                                  //  String path = HttpContext.Current.Server.MapPath("~/uploads/attendanceimage/"); //Path
                                    string imageName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                                    String path = "C:/inetpub/vhosts/vaoffice.in/"+ rs.FirstOrDefault().domainname + "/uploadocument/attendanceimage/";
                                    //set the image path
                                    string imgPath = Path.Combine(path, imageName);

                                    value.photo = value.photo.Replace(" ", "+");
                                    value.photo = value.photo.Replace("\"", "");

                                    byte[] imageBytes = Convert.FromBase64String(value.photo);
                                    File.WriteAllBytes(imgPath, imageBytes);

                                    value.photo = imageName;
                                }

                                value.employeeid = clid;
                                value.present = "P";
                                value.date = Convert.ToDateTime(DateTime.Today.Date.ToString("yyyy/MM/dd"));
                                value.intime= DateTime.Now;
                                db.attendance.Add(value);
                                db.SaveChanges();
                                id = value.id;

                                httpcode = HttpStatusCode.OK;
                            }
                        }
                    }
                }

                sw1 = "{" + "ID" + ":" + id + "}";

            }
            return Request.CreateResponse(httpcode, JsonConvert.DeserializeObject(sw1));
        }
            // PUT api/<controller>/5
            
        public HttpResponseMessage Put(int id, [FromBody] Attendance value)
            {
            string status = "Not Saved";
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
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
                        Attendance lg = db.attendance.Single(cou => cou.id == id);
                        db.Entry(lg).State = System.Data.Entity.EntityState.Modified;

                        if (value.photoout != null)
                        {
                            //String path = HttpContext.Current.Server.MapPath("~/uploads/attendanceimage/"); //Path
                            String path = "C:/inetpub/vhosts/vaoffice.in/" + rs.FirstOrDefault().domainname + "/uploadocument/attendanceimage/";
                            string imageName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                            //set the image path
                            string imgPath = Path.Combine(path, imageName);

                            value.photoout = value.photoout.Replace(" ", "+");
                            value.photoout = value.photoout.Replace("\"", "");

                            byte[] imageBytes = Convert.FromBase64String(value.photoout);
                            File.WriteAllBytes(imgPath, imageBytes);

                            lg.photoout = imageName;
                        }

                        lg.locationout = value.locationout;
                        lg.outtime = DateTime.Now;
                        db.SaveChanges();
                        status = "Attendance Update";
                    }
                }
 
                httpcode = HttpStatusCode.OK;
            }
                string sw1 = "{" + "status" + ":'" + status + "'," + "id" + ":" + id + "}";
                return Request.CreateResponse(httpcode, JsonConvert.DeserializeObject(sw1));
            }

        [Route("api/AttendanceApi/AttendanceDateWise")]
        [HttpGet]
        public HttpResponseMessage AttendanceDateWise(string vaofficeid, int userid, string tokenaccess,DateTime datefrom,DateTime dateto)
        {
            int month = DateTime.Today.Month;
            int day = DateTime.Today.Day;
            int yr = DateTime.Today.Year;
            // int monthdays = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            //string sql = "select day(intime), time(intime), time(outtime) from attendance where month(intime)=" + month + " order by intime";
            List<ReportDateAttendance> am = new List<ReportDateAttendance>();

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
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
                            string sql = "select attendance.id,employeeid, date(intime) as date,time(intime) as intime, time(outtime) as outtime,locationin,locationout,'' as employeename from attendance where Convert(intime,date) >='" + datefrom.ToString("yyyy/MM/dd") + "' and convert(intime,date) <='" + dateto.ToString("yyyy/MM/dd") + "' and employeeid>0 order by intime;";
                            var ts = db.Database.SqlQuery<ReportDateAttendance>(sql).ToList();
                            foreach (var item in ts)
                            {
                                var sapday = Convert.ToDateTime(item.date).Day;
                                var sapmonth = Convert.ToDateTime(item.date).Month;
                                var sapyear = Convert.ToDateTime(item.date).Year;
                                var showdate = (sapday + "-" + sapmonth + "-" + sapyear).ToString();
                                var emp = db.employee.FirstOrDefault(a => a.id == item.employeeid).name;
                                am.Add(new ReportDateAttendance
                                {
                                    id=item.id,
                                    employeeid = item.employeeid,
                                    employeename = emp,
                                    intime = item.intime,
                                    outtime = item.outtime,
                                    locationin = item.locationin,
                                    locationout = item.locationout,
                                    date = showdate
                                });
                            }
                        }
                    }
                }
            }
            return Request.CreateResponse(HttpStatusCode.OK, am);
        }
    }
}