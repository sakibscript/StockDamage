using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SubItemCode.Controllers
{
    public class SubItemCodeController : ApiController
    {
        [HttpPost]
        [Route("api/subitemcode/add")]
        public HttpResponseMessage Add(SubItemCodeDTO obj)
        {
            try
            {
                var data = SubItemCodeService.Add(obj);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/subitemcode/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = SubItemCodeService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Item not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/subitemcode/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = SubItemCodeService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Item data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/subitemcode/edit")]
        public HttpResponseMessage Edit(SubItemCodeDTO obj)
        {
            try
            {
                var data = SubItemCodeService.Edit(obj);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/subitemcode/delete")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = SubItemCodeService.Delete(id);
                if (!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Item not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Item deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}

