using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using mvcdatabase.Models;

namespace mvcdatabase.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> userManger;
        private readonly SignInManager<IdentityUser> signInManager;

        public AccountController(UserManager<IdentityUser> userManger, SignInManager<IdentityUser>signInManager)
        {
            this.userManger = userManger;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            if(ModelState.IsValid)
            {
                IdentityUser identityUser = new IdentityUser { UserName = viewModel.Name,Email = viewModel.Email, PhoneNumber = viewModel.Mobile};

                var result = await userManger.CreateAsync(identityUser,viewModel.Password);
                if (result.Succeeded)
                {
                    await signInManager.SignInAsync(identityUser, false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach(var Error  in result.Errors)
                    {
                        ModelState.AddModelError("", Error.Description);
                    }
                }
            }
            return View(viewModel);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel viewMdoel)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(viewMdoel.Name, viewMdoel.Password, viewMdoel.RememberMe, false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("","Invalid login credientials.");
                }
            }
            return View(viewMdoel);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
