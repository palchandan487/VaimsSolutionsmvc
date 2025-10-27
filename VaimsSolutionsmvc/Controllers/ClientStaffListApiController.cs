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
    public class ClientStaffListApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, int userid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ClientStaff> rslist3 = new List<ClientStaff>();
            List<ClientList> rslist1 = new List<ClientList>();
            List<StaffList> rslist2 = new List<StaffList>();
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
                            rslist1 = db.Database.SqlQuery<ClientList>("select id,clientgroup,fullname from client where status='Active' order by fullname").ToList();
                            rslist2 = db.Database.SqlQuery<StaffList>("select id,name from employee where status='Active' order by name").ToList();
                            rslist3.Add(new ClientStaff
                            {
                                clientlist=rslist1,
                                stafflist=rslist2
                            });
                            httpcode = HttpStatusCode.OK;
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist3);
        }
    }
}
public class ClientList
{
    public int id { get; set; }
    public string clientgroup { get; set; }
    public string fullname { get; set; }
}
public class StaffList
{
    public int id { get; set; }
    public string name { get; set; }
}
public class ClientStaff
{
    public List<ClientList> clientlist { get; set; }
    public List<StaffList> stafflist { get; set; }
}