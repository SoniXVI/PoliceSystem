using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PoliceSystem.Areas.Identity.Models;
using System.ComponentModel.DataAnnotations;


namespace YourProjectNamespace.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel : IValidatableObject
        {
            [Required]
            [Display(Name = "Full Name")]
            public string FullName { get; set; }

            [Required]
            [Display(Name = "Account Type")]
            public string Role { get; set; } // Officer or Citizen

            // Officer-only fields
            // Officer-only fields
            [Display(Name = "Badge Number")]
            public string? BadgeNumber { get; set; }

            [Display(Name = "Rank")]
            public string? Rank { get; set; }

            [Display(Name = "Department")]
            public string? Department { get; set; }

            // Citizen-only field
            [Display(Name = "ID Number")]
            public string? CitizenIdNumber { get; set; }


            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required]
            [StringLength(100, MinimumLength = 4, ErrorMessage = "The {0} must be at least {2} characters long.")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            // Conditional validation
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                if (Role == "Officer")
                {
                    if (string.IsNullOrWhiteSpace(BadgeNumber))
                        yield return new ValidationResult("Badge Number is required for officers.", new[] { nameof(BadgeNumber) });
                    if (string.IsNullOrWhiteSpace(Rank))
                        yield return new ValidationResult("Rank is required for officers.", new[] { nameof(Rank) });
                    if (string.IsNullOrWhiteSpace(Department))
                        yield return new ValidationResult("Department is required for officers.", new[] { nameof(Department) });
                }
                else if (Role == "Citizen")
                {
                    if (string.IsNullOrWhiteSpace(CitizenIdNumber))
                        yield return new ValidationResult("ID Number is required for citizens.", new[] { nameof(CitizenIdNumber) });
                }
            }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = Input.Email,
                    Email = Input.Email,
                    FullName = Input.FullName,
                    CreatedAt = DateTime.UtcNow
                };

                if (Input.Role == "Officer")
                {
                    user.BadgeNumber = Input.BadgeNumber;
                    user.Rank = Input.Rank;
                    user.Department = Input.Department;
                }
                else if (Input.Role == "Citizen")
                {
                    user.CitizenIdNumber = Input.CitizenIdNumber;
                }

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    if (!await _roleManager.RoleExistsAsync(Input.Role))
                        await _roleManager.CreateAsync(new IdentityRole(Input.Role));

                    await _userManager.AddToRoleAsync(user, Input.Role);

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}
