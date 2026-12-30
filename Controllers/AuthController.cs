using System.Text.RegularExpressions;
using GestionPressing.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionPressing.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ==================== LOGIN ====================

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return User.IsInRole("Admin")
                    ? RedirectToAction("Index", "ArticleService")
                    : RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                isPersistent: model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                string role = isAdmin ? "Admin" : "Client";

                SaveUserToSession(user, role);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return isAdmin
                    ? RedirectToAction("Index", "ArticleService")
                    : RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            return View(model);
        }

        // ==================== REGISTER (CLIENT) ====================

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NomComplet))
            {
                ModelState.AddModelError(nameof(model.NomComplet), "Le nom complet est obligatoire.");
            }

            // Validation stricte du téléphone si renseigné (10 chiffres commençant par 0, sans +212)
            string? telephoneValide = null;
            if (!string.IsNullOrEmpty(model.Telephone))
            {
                string telClean = model.Telephone.Trim();
                if (!Regex.IsMatch(telClean, @"^0\d{9}$"))
                {
                    ModelState.AddModelError(nameof(model.Telephone), "Le numéro de téléphone doit contenir exactement 10 chiffres sans +212 (ex: 0657890076).");
                }
                else
                {
                    telephoneValide = telClean;
                }
            }

            // Validation stricte de l'adresse si renseignée (interdire espaces seuls ou guillemets vides)
            string? adresseValide = null;
            if (!string.IsNullOrEmpty(model.Adresse))
            {
                string adrClean = model.Adresse.Trim().Trim('"', '\'');
                if (adrClean.Count(char.IsLetterOrDigit) < 3)
                {
                    ModelState.AddModelError(nameof(model.Adresse), "Veuillez saisir une adresse valide (au moins 3 caractères alphanumériques) ou laissez le champ vide.");
                }
                else
                {
                    adresseValide = adrClean;
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                NomComplet = model.NomComplet.Trim(),
                PhoneNumber = telephoneValide,
                Adresse = adresseValide,
                DateInscription = DateTime.Now
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (createResult.Succeeded)
            {
                // Attribution automatique du rôle Client
                await _userManager.AddToRoleAsync(user, "Client");

                // Connexion immédiate après inscription
                await _signInManager.SignInAsync(user, isPersistent: false);

                SaveUserToSession(user, "Client");

                return RedirectToAction("Index", "Home");
            }

            // Traduction des erreurs Identity en français
            foreach (var error in createResult.Errors)
            {
                string message = error.Code switch
                {
                    "DuplicateEmail" or "DuplicateUserName" => "Un compte existe déjà avec cette adresse email.",
                    "PasswordTooShort" => "Le mot de passe doit contenir au moins 6 caractères.",
                    "PasswordRequiresDigit" => "Le mot de passe doit contenir au moins un chiffre (0-9).",
                    "PasswordRequiresLower" => "Le mot de passe doit contenir au moins une lettre minuscule.",
                    _ => error.Description
                };
                ModelState.AddModelError("", message);
            }

            return View(model);
        }

        // ==================== LOGOUT & ACCESS DENIED ====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ==================== HELPER SESSION ====================

        private void SaveUserToSession(ApplicationUser user, string role)
        {
            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.NomComplet);
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);
            HttpContext.Session.SetString("UserRole", role);
        }
    }
}
