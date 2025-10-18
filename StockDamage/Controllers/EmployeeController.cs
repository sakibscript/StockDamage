using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Employee.Controllers
{
    public class EmployeeController : ApiController
    {
        [HttpPost]
        [Route("api/employee/add")]
        public HttpResponseMessage Add(EmployeeDTO e)
        {
            try
            {
                var data = EmployeeService.Add(e);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/employee/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = EmployeeService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Employee not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/employee/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = EmployeeService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Employee data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/employee/edit")]
        public HttpResponseMessage Edit(EmployeeDTO e)
        {
            try
            {
                var data = EmployeeService.Edit(e);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/employee/delete")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = EmployeeService.Delete(id);
                if (!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Employee not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Employee deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    
}
}
