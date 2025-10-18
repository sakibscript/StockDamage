using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Currency.Controllers
{
    public class CurrencyController : ApiController
    {
        [HttpPost]
        [Route("api/currency/add")]
        public HttpResponseMessage Add(CurrencyDTO c)
        {
            try
            {
                var data = CurrencyService.Add(c);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/currency/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = CurrencyService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Currency not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/currency/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = CurrencyService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Currency data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/currency/edit")]
        public HttpResponseMessage Edit(CurrencyDTO c)
        {
            try
            {
                var data = CurrencyService.Edit(c);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/currency/delete")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = CurrencyService.Delete(id);
                if (!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Currency not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Currency deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    
}
}
