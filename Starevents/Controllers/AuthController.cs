using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Starevents.Models;
using Starevents.ViewModels;
using Starevents.Services;
using System.Threading.Tasks;
using System;

namespace Starevents.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        // Login
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var email = model.Email ?? string.Empty;
            var password = model.Password ?? string.Empty;

            // Find user by email
            var user = await _userManager.FindByEmailAsync(email);

            // Null check for user and IsActive
            if (user == null || !user.IsActive || string.IsNullOrWhiteSpace(user.UserName))
            {
                ModelState.AddModelError("", "Invalid login!");
                return View(model);
            }

            // Use UserName for PasswordSignInAsync (not email)
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, password, model.RememberMe, false);

            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Dashboard", "Admin");
                if (await _userManager.IsInRoleAsync(user, "Organizer"))
                    return RedirectToAction("Dashboard", "Organizer");
                if (await _userManager.IsInRoleAsync(user, "Customer"))
                    return RedirectToAction("Dashboard", "Customer");
                // fallback
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Invalid login!");
            return View(model);
        }

        // Register
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var email = model.Email ?? string.Empty;
            var password = model.Password ?? string.Empty;
            var role = model.Role ?? "Customer";

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = model.FullName,
                Address = model.Address,
                ProfileImage = model.ProfileImage,
                DateOfBirth = model.DateOfBirth,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role);
                return RedirectToAction("Login");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }

        // Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // Forgot Password
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel { Email = string.Empty });
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["Error"] = "Email not found.";
                return View(model);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action("ResetPassword", "Auth", new { email = user.Email, token = token }, Request.Scheme);

            await _emailSender.SendEmailAsync(
                user.Email!,
                "Reset your StarEvents password",
                $"Please reset your password by <a href='{callbackUrl}'>clicking here</a>."
            );

            TempData["Success"] = "Password reset link has been sent to your email.";
            return View(new ForgotPasswordViewModel { Email = string.Empty });
        }

        // Reset Password
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            var model = new ResetPasswordViewModel
            {
                Email = email ?? string.Empty,
                Token = token ?? string.Empty,
                NewPassword = string.Empty
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["Error"] = "Invalid request.";
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["Success"] = "Your password has been reset! Please login.";
                return RedirectToAction("Login");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }
    }
}