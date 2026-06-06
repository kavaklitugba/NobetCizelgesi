using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace NobetCizelgesi.Controllers;

[Authorize]
public abstract class BaseController : Controller
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected string CurrentUsername =>
        User.FindFirstValue(ClaimTypes.Name) ?? "";

    protected string CurrentHospitalName =>
        User.FindFirstValue("HospitalName") ?? "";

    protected bool IsAdmin =>
        User.FindFirstValue("IsAdmin") == "true";
}
