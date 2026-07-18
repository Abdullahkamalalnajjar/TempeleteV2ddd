using Microsoft.AspNetCore.Mvc;
using EnterpriseDDD.Api.Extensions;
using EnterpriseDDD.Domain.Common.Results;

namespace EnterpriseDDD.Api.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    protected ActionResult Problem(List<Error> errors) => this.ToActionResult(errors);
}
