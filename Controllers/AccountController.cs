using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace SSO.Client.HRIS.Controllers
{
    public class AccountController : Controller
    {
        // =========================
        // LOGIN
        // =========================
        public IActionResult Login(string returnUrl = "/Dashboard")
        {
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = returnUrl
            }, "oidc");
        }

        // =========================
        // LOGOUT (CRITICAL)
        // =========================
        public IActionResult Logout()
        {
            return SignOut(
                new AuthenticationProperties
                {
                    RedirectUri = "/"
                },
                "hris_cookie",
                "oidc"
            );
        }
    }
}
