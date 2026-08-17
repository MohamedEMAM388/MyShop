using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using myshop.Entities.Models;
using myShop.BLL.DTOS.Account;
using myShop.BLL.Services.EmailService;

namespace myshop.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<ApplicationUser> userManager ,
                                      SignInManager<ApplicationUser> signInManager,
                                      IEmailService _emailService ,
                                      ILogger<AccountController> logger) 

        {
            _userManager = userManager;
            _signInManager = signInManager;
            this._emailService = _emailService;
            _logger = logger;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            // Validate Model
            if (!ModelState.IsValid)
                return View(model);


            // Find User
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                ModelState.AddModelError(
                    "InvalidLogin",
                    "Invalid Email Or Password"
                );

                return View(model);
            }


            // Sign In
            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );


            if (result.Succeeded)
            {
                // Admin
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction(
                        "Index",
                        "Home"
                    );
                }

                // Customer
                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }


            if (result.IsLockedOut)
                ModelState.AddModelError(
                    "InvalidLogin",
                    "Your account is locked out."
                );
            else if (result.IsNotAllowed)
                ModelState.AddModelError(
                    "InvalidLogin",
                    "Your account is not allowed."
                );
            else
                ModelState.AddModelError(
                    "InvalidLogin",
                    "Invalid Email or Password."
                );



            return View(model);
        }

        [HttpGet]
        public IActionResult Register() {

            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO model) { 
        
            if(!ModelState.IsValid)
                return View(model);

            // create application user 
            var usre = new ApplicationUser()
            {
                Name = model.Name,
                Email = model.Email,
                UserName = model.Email,
                Address = model.Address,
                City = model.City
            };

            var result = await _userManager.CreateAsync(usre , model.Password);

            if (result.Succeeded) {


                await _userManager.AddToRoleAsync(usre, "Customer");

                try
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(),
                       "EmailTemplates", "WelcomeEmail.html");
                    var body = await System.IO.File.ReadAllTextAsync(path);
                    body = body.Replace("{{CustomerName}}", usre.Name);
                    await _emailService.SendAsync(usre.Email, "Welcome To My Shop", body);
                }
                catch (Exception ex)
                {

                    _logger.LogError(ex, "Failed to send welcome email to{Email}", usre.Email);

                }

                // redirect to login page 
                return RedirectToAction(nameof(Login));
            }

            // represnt error 
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);

            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout() {

            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        
        }
    }
}
