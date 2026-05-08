using System;
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTaskFlowAPI.Models;

[ApiController]
public class BaseController : ControllerBase
{
    protected CurrentUser GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(userId))
            throw new InvalidOperationException("User is not authenticated.");

        var roleString = role == "1" ? "admin" : "user";

        return new CurrentUser
        {
            Id = Guid.Parse(userId),
            Role = roleString,
            IsAdmin = role == "1"
        };
    }
}