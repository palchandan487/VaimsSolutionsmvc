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
    public class CheckTokenApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, string usertype, string userid, string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            var result = "Deactive";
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
                    if(usertype == "Office")
                    {
                        var uid = Convert.ToInt32(userid);
                        if (!string.IsNullOrEmpty(tokenaccess))
                        {
                            var wlid = db.user.FirstOrDefault(a => a.userid == uid && a.tokenaccess == tokenaccess && a.Inactive=="True");
                            if (wlid != null)
                            {
                                result = "Active";
                                httpcode = HttpStatusCode.OK;
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(tokenaccess))
                        {
                            var wlid = db.client.FirstOrDefault(a => a.clientuserid == userid && a.tokenaccess == tokenaccess && a.status=="Active");
                            if (wlid != null)
                            {
                                result = "Active";
                                httpcode = HttpStatusCode.OK;
                            }
                        }
                    }
                    
                }

            }
            return Request.CreateResponse(httpcode, result);
        }
    }
}