using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ClientDocumentApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<clientdocument> rslist = new List<clientdocument>();
            if (rs.Count() > 0)
            {
                 string ip = "97.74.80.135";
               // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";

                //string reqBook = "";
                //using (DatabaseContext db = new DatabaseContext(constring))
                //{
                //    var rslist1 = db.Database.SqlQuery<clientdocument>("select client_document.id,client_document.clientid,client_document.documentname,client_document.image from client_document,client where client.id=client_document.clientid and client.clientuserid='" + clientuserid + "' and status='Active' ").ToList();
                //    if (rslist1.Count() > 0)
                //    {
                //        if(!string.IsNullOrEmpty(rslist1.FirstOrDefault().image))
                //        reqBook = "C:/inetpub/vhosts/vaoffice.in/vaimsadvisors.vaoffice.in/uploadocument/" + rslist1.FirstOrDefault().image;
                //    }
                //}
                //var dataStream = new MemoryStream();
                //if (reqBook != "")
                //{
                //    var dataBytes = File.ReadAllBytes(reqBook);
                //    //adding bytes to memory stream
                //    dataStream = new MemoryStream(dataBytes);
                //}
                if (!string.IsNullOrEmpty(tokenaccess))
                {
                    using (DatabaseContext db = new DatabaseContext(constring))
                    {
                        rslist = db.Database.SqlQuery<clientdocument>("select client_document.id,client_document.clientid,client_document.documentname,client_document.image,client_document.uploadedby from client_document,client where client.id=client_document.clientid and client.clientuserid='" + clientuserid + "' and status='Active' and client.tokenaccess='" + tokenaccess + "' ").ToList();
                    }
                }
            }
            return Request.CreateResponse(httpcode, rslist);
        }
        [HttpGet]
        [Route("api/ClientDocumentApi/GetFile")]
        public HttpResponseMessage GetFile(string vaofficeid, string clientuserid, string fileName, string tokenaccess)
        {
            //Create HTTP Response.
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            string domainname = "";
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
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == clientuserid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            domainname = rs.FirstOrDefault().domainname;
                        }
                    }
                }
                //Set the File Path.
                //string filePath = HttpContext.Current.Server.MapPath("~/uploads/") + fileName;
                WebClient client = new WebClient();
                //if (!File.Exists(filePath))
                //{
                //    //Throw 404 (Not Found) exception if File not found.
                //    response.StatusCode = HttpStatusCode.NotFound;
                //    response.ReasonPhrase = string.Format("File not found: {0} .", fileName);
                //    throw new HttpResponseException(response);
                //}
                //Read the File into a Byte Array.
                //byte[] bytes = File.ReadAllBytes(filePath);
                byte[] bytes = client.DownloadData(domainname + "uploadocument/" + fileName + " ");

                //Set the Response Content.
                response.Content = new ByteArrayContent(bytes);

                //Set the Response Content Length.
                response.Content.Headers.ContentLength = bytes.LongLength;

                //Set the Content Disposition Header Value and FileName.
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentDisposition.FileName = fileName;

                //Set the File Content Type.
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(fileName));
                //string sw1 = "{filePath" + ":'" + filePath + "'}";
                // return Request.CreateResponse(response.StatusCode, JsonConvert.DeserializeObject(sw1));
            }
            return response;
        }
        [HttpGet]
        [Route("api/ClientDocumentApi/GetFile1")]
        public HttpResponseMessage GetFile1(string vaofficeid, string clientuserid, string fileName, string tokenaccess)
        {
            //Create HTTP Response.
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            string domainname = "";
            String file = "";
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
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == clientuserid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            domainname = rs.FirstOrDefault().domainname;
                        }
                    }
                }
                //Set the File Path.
                //string filePath = HttpContext.Current.Server.MapPath("~/uploads/") + fileName;
                WebClient client = new WebClient();
                //if (!File.Exists(filePath))
                //{
                //    //Throw 404 (Not Found) exception if File not found.
                //    response.StatusCode = HttpStatusCode.NotFound;
                //    response.ReasonPhrase = string.Format("File not found: {0} .", fileName);
                //    throw new HttpResponseException(response);
                //}
                //Read the File into a Byte Array.
                //byte[] bytes = File.ReadAllBytes(filePath);
                byte[] bytes = client.DownloadData(domainname + "uploadocument/" + fileName + " ");
                file = Convert.ToBase64String(bytes);
                //Set the Response Content.
                response.Content = new ByteArrayContent(bytes);

                //Set the Response Content Length.
                response.Content.Headers.ContentLength = bytes.LongLength;

                //Set the Content Disposition Header Value and FileName.
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentDisposition.FileName = fileName;

                //Set the File Content Type.
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(fileName));
                //string sw1 = "{filePath" + ":'" + filePath + "'}";
                // return Request.CreateResponse(response.StatusCode, JsonConvert.DeserializeObject(sw1));
            }
            HttpStatusCode httpcode = HttpStatusCode.OK;
            return Request.CreateResponse(httpcode,file);
        }
    }

}