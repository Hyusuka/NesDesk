namespace NexDesk.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    // Implementation for Users management would go here
    // e.g., GetUsers, GetUser, CreateUser, UpdateUser, DeleteUser
    // each endpoint protected by specific permissions like:
    // [Authorize(Policy = "users.read")]
    // [Authorize(Policy = "users.create")]
}
