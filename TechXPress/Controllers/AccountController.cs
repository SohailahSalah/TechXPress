using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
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

            await SignInWithJwtAsync(token);

            // لو أدمن يروح لصفحة الأدمن، ولو يوزر عادي يروح للهوم
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "AdminOrders");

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
            // يقرأ الـ UserID من الـ Cookie لو مسجل دخول، ولو لسه مسجلش يفتح بـ 1 مؤقتاً للتجربة
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.TryParse(userIdClaim, out int id) ? id : 1;

            var user = await _httpClient.GetFromJsonAsync<UserDTO>($"api/account/users/{currentUserId}");
            var orders = await _httpClient.GetFromJsonAsync<List<OrderDTO>>($"api/orders/user/{currentUserId}");

            ViewBag.Orders = orders ?? new List<OrderDTO>();
            return View("~/Views/Profile/Profile.cshtml", user ?? new UserDTO { UserID = currentUserId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UserDTO updatedUser)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/account/users/{updatedUser.UserID}", updatedUser);
            if (!response.IsSuccessStatusCode)
                return BadRequest("Could not update profile.");

            return Ok();
        }

        // دالة مساعدة تفك الـ JWT Token وتخزن بيانات اليوزر والـ Role في الـ Cookie
        private async Task SignInWithJwtAsync(string token)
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
        }
    }
}
