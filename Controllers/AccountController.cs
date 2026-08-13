using System;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using LoopFlow.Models;
using LoopFlow.Services;
using PasswordHasher = LoopFlow.Services.PasswordHasher;

namespace LoopFlow.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        private IAuthenticationManager AuthenticationManager => HttpContext.GetOwinContext().Authentication;

        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = db.DomainUsers.FirstOrDefault(u => u.Email.ToLower() == model.Email.ToLower());
            if (user == null || !user.IsActive || !PasswordHasher.VerifyPassword(model.Password, user.PasswordHash, user.Salt))
            {
                ModelState.AddModelError("", "Invalid email address or password.");
                return View(model);
            }

            // Update Last Login Timestamp
            user.LastLoginAt = DateTime.UtcNow;
            db.SaveChanges();

            // Issue OWIN Auth Cookie
            SignInUser(user, model.RememberMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToDashboard(user.Role);
        }

        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (db.DomainUsers.Any(u => u.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "An account with this email address already exists.");
                return View(model);
            }

            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(model.Password, salt);

            var newUser = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                BusinessName = model.BusinessName,
                Role = model.Role ?? "Buyer",
                PasswordHash = hash,
                Salt = salt,
                IsActive = true,
                IsVerified = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            db.DomainUsers.Add(newUser);
            db.SaveChanges();

            // Initialize associated LoopAccount profile
            var loopAccount = new LoopAccount
            {
                UserId = newUser.Id,
                AccountNumber = "LF-" + (100000 + newUser.Id),
                WalletNumber = "WAL-" + (100000 + newUser.Id),
                LoopAccountId = "ACC-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                LoopWalletId = "WLT-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                IsWalletCreated = true,
                IsAccountLinked = true,
                WalletBalance = 0m,
                AccountBalance = 0m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            db.LoopAccounts.Add(loopAccount);
            db.SaveChanges();

            SignInUser(newUser, isPersistent: false);
            return RedirectToDashboard(newUser.Role);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            if (Response.Cookies["CurrentRole"] != null)
            {
                var c = new HttpCookie("CurrentRole") { Expires = DateTime.Now.AddDays(-1) };
                Response.Cookies.Add(c);
            }

            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // GET: /Account/SwitchRole (Role switching helper)
        public ActionResult SwitchRole(string role)
        {
            var cookie = new HttpCookie("CurrentRole", role)
            {
                Expires = DateTime.Now.AddDays(7)
            };
            Response.Cookies.Add(cookie);

            return RedirectToDashboard(role);
        }

        // Private helper to issue OWIN Claims Cookie
        private void SignInUser(User user, bool isPersistent)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "Buyer"),
                new Claim("BusinessName", user.BusinessName ?? "")
            };

            var identity = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);
            AuthenticationManager.SignIn(new AuthenticationProperties { IsPersistent = isPersistent }, identity);

            // Also set cookie for backward compatibility with existing views
            var cookie = new HttpCookie("CurrentRole", user.Role)
            {
                Expires = DateTime.Now.AddDays(7)
            };
            Response.Cookies.Add(cookie);
        }

        private ActionResult RedirectToDashboard(string role)
        {
            switch (role)
            {
                case "Supplier":
                    return RedirectToAction("Index", "Supplier");
                case "Financier":
                    return RedirectToAction("Index", "Financier");
                default:
                    return RedirectToAction("Index", "Buyer");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // Helper class for OWIN external login challenges
        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary["XsrfId"] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
    }
}