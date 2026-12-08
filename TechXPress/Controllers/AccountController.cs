using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using TechXPress.Models.Account;
using TechXPress.Models.Order;

namespace TechXPress.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
        }

        private void AttachJwtToken()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return View(loginDto);

            var response = await _httpClient.PostAsJsonAsync("api/account/login", loginDto);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(loginDto);
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("token").GetString();

            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Authentication token missing.");
                return View(loginDto);
            }

            var principal = await SignInWithJwtAsync(token);

            // لو أدمن يروح لصفحة الأدمن، ولو يوزر عادي يروح للهوم
            if (principal.IsInRole("Admin"))
                return RedirectToAction("Orders", "AdminOrders");

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO registerDto)
        {
            if (!ModelState.IsValid)
                return View(registerDto);

            var response = await _httpClient.PostAsJsonAsync("api/account/register", registerDto);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", error);
                return View(registerDto);
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("token").GetString();

            if (!string.IsNullOrEmpty(token))
            {
                await SignInWithJwtAsync(token);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int currentUserId))
            {
                return RedirectToAction("Login");
            }

            AttachJwtToken();
            var user = await _httpClient.GetFromJsonAsync<UserDTO>($"api/account/users/{currentUserId}");
            var orders = await _httpClient.GetFromJsonAsync<List<OrderDTO>>($"api/orders/user/{currentUserId}");

            ViewBag.Orders = orders ?? new List<OrderDTO>();
            return View("~/Views/Profile.cshtml", user ?? new UserDTO { UserID = currentUserId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UserDTO updatedUser)
        {
            AttachJwtToken();
            var response = await _httpClient.PutAsJsonAsync($"api/account/users/{updatedUser.UserID}", updatedUser);
            if (!response.IsSuccessStatusCode)
                return BadRequest("Could not update profile.");

            return Ok();
        }

        private async Task<ClaimsPrincipal> SignInWithJwtAsync(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var claims = new List<Claim>
            {
                new Claim("JwtToken", token)
            };

            foreach (var claim in jwtToken.Claims)
            {
                if (claim.Type == "nameid" || claim.Type == ClaimTypes.NameIdentifier || claim.Type == JwtRegisteredClaimNames.Sub)
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, claim.Value));
                else if (claim.Type == "email" || claim.Type == JwtRegisteredClaimNames.Email)
                    claims.Add(new Claim(ClaimTypes.Email, claim.Value));
                else if (claim.Type == "given_name" || claim.Type == JwtRegisteredClaimNames.GivenName)
                    claims.Add(new Claim(ClaimTypes.Name, claim.Value));
                else if (claim.Type == "role" || claim.Type == ClaimTypes.Role)
                    claims.Add(new Claim(ClaimTypes.Role, claim.Value));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            HttpContext.Session.SetString("JwtToken", token);

            return principal;
        }
        [HttpPost]
        [AllowAnonymous]
        public IActionResult ExternalLogin(string provider = "Google", string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var email = authenticateResult.Principal?.FindFirstValue(ClaimTypes.Email);
            var name = authenticateResult.Principal?.FindFirstValue(ClaimTypes.Name) ?? email ?? "Google User";

            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Could not retrieve email from Google.");
                return RedirectToAction(nameof(Login));
            }

            var response = await _httpClient.PostAsJsonAsync("api/account/google-login", new
            {
                Email = email,
                FullName = name
            });

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Google login failed.");
                return RedirectToAction(nameof(Login));
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("token").GetString();

            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Authentication token missing.");
                return RedirectToAction(nameof(Login));
            }

            var principal = await SignInWithJwtAsync(token);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            if (principal.IsInRole("Admin"))
                return RedirectToAction("Index", "AdminOrders");

            return RedirectToAction("Index", "Home");
        }
    }
}
