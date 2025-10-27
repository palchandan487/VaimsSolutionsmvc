using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ChangePasswordApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] ChangePassword value)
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
                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "';");
                con.Open();
                MySqlCommand cmd = new MySqlCommand("update client set password='" + value.newpass + "' where clientuserid='" + value.clientuserid + "' and password='" + value.oldpass + "' and tokenaccess='" + value.tokenaccess + "' and status='Active' ", con);
                int t=cmd.ExecuteNonQuery();
                
                con.Close();
                if(t>0)
                httpcode = HttpStatusCode.OK;
            }

            return Request.CreateResponse(httpcode);
        }
    }
}