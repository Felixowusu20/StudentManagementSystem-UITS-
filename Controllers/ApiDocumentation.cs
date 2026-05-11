using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace StudentPortalApi.Controllers;
[ApiVersion("1.0")]
[ApiVersion("1.1")]
[ApiController]
[Route("api/v{version:apiVersion}/docs")]
public sealed class ApiDocumentationController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Get()
    {        var apiDocs = new
        {
            Endpoints = new[]       
            {
                new
                {
                    Method = "GET",
                    Route = "/api/v{version}/students",
                    Description = "Retrieves a list of all students."
                },
                new
                {
                    Method = "GET",
                    Route = "/api/v{version}/students/{id}",
                    Description = "Retrieves a specific student by their ID."
                },
                new
                {
                    Method = "POST",
                    Route = "/api/v{version}/students",
                    Description = "Creates a new student record."
                },
                new
                {
                    Method = "PATCH",
                    Route = "/api/v{version}/students/{id}",
                    Description = "Partially updates an existing student record."
                },
                new
                {
                    Method = "DELETE",
                    Route = "/api/v{version}/students/{id}",
                    Description = "Deletes a specific student record by their ID."
                }
            }
        };

        return Ok(System.Text.Json.JsonSerializer.Serialize(apiDocs));
    }
}