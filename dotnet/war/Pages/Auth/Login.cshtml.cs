using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using user;

namespace cinema.Pages.Auth;

[AllowAnonymous]
public sealed class LoginModel : PageModel
{
    [BindProperty]
    public string Login { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string ReturnUrl { get; private set; } = "/";
    public string ErrorMessage { get; private set; }

    public void OnGet(string returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
        try
        {
            UserEJBBean userEJB = new();
            userEJB.testLogin(Login, Password, null, null);
            ApjCore.Historique.MapUtilisateur user = userEJB.getUser();

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, user.getTuppleID()),
                new Claim(ClaimTypes.Name, user.getLoginuser() ?? string.Empty),
                new Claim(ClaimTypes.Role, user.getIdrole() ?? string.Empty),
                new Claim("rang", user.getRang().ToString(System.Globalization.CultureInfo.InvariantCulture)),
                new Claim("nomuser", user.getNomuser() ?? string.Empty),
                new Claim("adruser", user.getAdruser() ?? string.Empty),
                new Claim("idrole", user.getIdrole() ?? string.Empty)
            };
            ClaimsPrincipal principal = new(new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme));

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);
            return LocalRedirect(ReturnUrl);
        }
        catch (Exception)
        {
            ErrorMessage = "Identifiant ou mot de passe invalide.";
            return Page();
        }
    }
}