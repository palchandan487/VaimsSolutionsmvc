using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ClientApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ClientInfo> rslist = new List<ClientInfo>();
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
                        string clid = "";
                        rslist = db.Database.SqlQuery<ClientInfo>("select id,clientgroup,fullname,phone from client where status='Active' and fullname!='General Work' ").ToList();
                    }
                }
               
            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}
public class ClientInfo
{
    public int id { get; set; }
    public string clientgroup { get; set; }
    public string fullname { get; set; }
    public string phone { get; set; }
}