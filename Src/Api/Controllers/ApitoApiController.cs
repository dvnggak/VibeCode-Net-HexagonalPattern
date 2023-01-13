using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace MsCbm.Api.Controllers;

/// <summary>
/// Represents RESTful of ApitoApi
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/apitoapi")]
public class ApitoApiController : ApiControllerBase
{
}