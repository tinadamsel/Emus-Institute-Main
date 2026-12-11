using Azure;
using Core.Config;
using Core.DB;
using Core.Models;
using Core.ViewModels;
using Logic.Helpers;
using Logic.IHelpers;
using Logic.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;

namespace e_college.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserHelper _userHelper;
        private readonly IGeneralConfiguration _generalConfiguration;
        private readonly IDropDownHelper _dropdownHelper;
        private readonly IPaymentHelper _paymentHelper;
        private readonly IPaystackHelper _paystackHelper;
        private readonly IEmailService _emailService;

        public AccountController(
            AppDbContext context,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IUserHelper userHelper,
            IGeneralConfiguration generalConfiguration,
            IDropDownHelper dropdownHelper,
            IPaymentHelper paymentHelper,
            IPaystackHelper paystackHelper,
            IEmailService emailService)
        {
            _signInManager = signInManager;
            _context = context;
            _userManager = userManager;
            _userHelper = userHelper;
            _generalConfiguration = generalConfiguration;
            _dropdownHelper = dropdownHelper;
            _paymentHelper = paymentHelper;
            _paystackHelper = paystackHelper;
            _emailService = emailService;
        }
        [HttpGet]
        public IActionResult StudentRegistration()
        {
            ViewBag.Departments = _dropdownHelper.DropdownOfDepartments(excludeScholarship: true);
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> StudentRegistration(string userDetails, string refLink)
        {
            if (userDetails != null)
            {
                var appUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewModel>(userDetails);
                if (appUserViewModel != null)
                {
                    var checkEmail = await _userHelper.FindByEmailAsync(appUserViewModel.Email).ConfigureAwait(false);
                    if (checkEmail != null)
                    {
                        return Json(new { isError = true, msg = "Email Already Exists" });
                    }
                    if (appUserViewModel.DepartmentId == 0)
                    {
                        return Json(new { isError = true, msg = "Please select a department" });
                    }
                    var selectedDepartment = _context.Departments.FirstOrDefault(d => d.Id == appUserViewModel.DepartmentId && d.Active && !d.Deleted);
                    if (selectedDepartment == null)
                    {
                        return Json(new { isError = true, msg = "Please select a valid department" });
                    }
                    if (selectedDepartment.IsUnderScholarship)
                    {
                        return Json(new { isError = true, msg = "This department is only available through the scholarship program" });
                    }
                    if (appUserViewModel.Password != appUserViewModel.ConfirmPassword)
                    {
                        return Json(new { isError = true, msg = "Password and Confirm password do not match" });
                    }
                    if (appUserViewModel.Password.Length < 8)
                    {
                        return Json(new { isError = true, msg = "Password must be from 8 characters" });
                    }
                    appUserViewModel.IsCohort = false;
                    string linkToClick = HttpContext.Request.Scheme.ToString() + "://" +
                    HttpContext.Request.Host.ToString() + "/Account/EvaluateCredentials?userId=";

                    var createStudent = await _userHelper.RegisterStudent(appUserViewModel, linkToClick, refLink).ConfigureAwait(false);
                    if (createStudent)
                    {
                        return Json(new { isError = false, msg = "Registration Successful, Login to your email and follow the instructions" });
                    }
                    return Json(new { isError = true, msg = "Unable to register" });
                }
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public IActionResult CohortRegistration()
        {
            ViewBag.Departments = _dropdownHelper.DropdownOfDepartments(excludeScholarship: true);
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> CohortRegistration(string userDetails, string refLink)
        {
            if (userDetails != null)
            {
                var appUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewModel>(userDetails);
                if (appUserViewModel != null)
                {
                    var checkEmail = await _userHelper.FindByEmailAsync(appUserViewModel.Email).ConfigureAwait(false);
                    if (checkEmail != null)
                    {
                        return Json(new { isError = true, msg = "Email Already Exists" });
                    }
                    if (appUserViewModel.DepartmentId == 0)
                    {
                        return Json(new { isError = true, msg = "Please select a department" });
                    }
                    var selectedDepartment = _context.Departments.FirstOrDefault(d => d.Id == appUserViewModel.DepartmentId && d.Active && !d.Deleted);
                    if (selectedDepartment == null)
                    {
                        return Json(new { isError = true, msg = "Please select a valid department" });
                    }
                    if (selectedDepartment.IsUnderScholarship)
                    {
                        return Json(new { isError = true, msg = "This department is only available through the scholarship program" });
                    }
                    if (appUserViewModel.Password != appUserViewModel.ConfirmPassword)
                    {
                        return Json(new { isError = true, msg = "Password and Confirm password do not match" });
                    }
                    if (appUserViewModel.Password.Length < 8)
                    {
                        return Json(new { isError = true, msg = "Password must be from 8 characters" });
                    }

                    appUserViewModel.IsCohort = true;
                    string linkToClick = HttpContext.Request.Scheme.ToString() + "://" +
                    HttpContext.Request.Host.ToString() + "/Account/EvaluateCredentials?userId=";

                    var createStudent = await _userHelper.RegisterStudent(appUserViewModel, linkToClick, refLink).ConfigureAwait(false);
                    if (createStudent)
                    {
                        return Json(new { isError = false, msg = "Cohort registration successful. Login to your email and follow the instructions" });
                    }
                    return Json(new { isError = true, msg = "Unable to register" });
                }
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public IActionResult IntakeRegistration()
        {
            ViewBag.Departments = _dropdownHelper.DropdownOfDepartments(excludeScholarship: true);
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> IntakeRegistration(string userDetails, string refLink)
        {
            if (userDetails != null)
            {
                var appUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewModel>(userDetails);
                if (appUserViewModel != null)
                {
                    var checkEmail = await _userHelper.FindByEmailAsync(appUserViewModel.Email).ConfigureAwait(false);
                    if (checkEmail != null)
                    {
                        return Json(new { isError = true, msg = "Email Already Exists" });
                    }
                    if (appUserViewModel.DepartmentId == 0)
                    {
                        return Json(new { isError = true, msg = "Please select a department" });
                    }
                    var selectedDepartment = _context.Departments.FirstOrDefault(d => d.Id == appUserViewModel.DepartmentId && d.Active && !d.Deleted);
                    if (selectedDepartment == null)
                    {
                        return Json(new { isError = true, msg = "Please select a valid department" });
                    }
                    if (selectedDepartment.IsUnderScholarship)
                    {
                        return Json(new { isError = true, msg = "This department is only available through the scholarship program" });
                    }
                    if (appUserViewModel.Password != appUserViewModel.ConfirmPassword)
                    {
                        return Json(new { isError = true, msg = "Password and Confirm password do not match" });
                    }
                    if (appUserViewModel.Password.Length < 8)
                    {
                        return Json(new { isError = true, msg = "Password must be from 8 characters" });
                    }

                    appUserViewModel.IsIntake = true;
                    appUserViewModel.IsCohort = false;
                    var createStudent = await _userHelper.RegisterIntakeStudent(appUserViewModel, refLink).ConfigureAwait(false);
                    if (createStudent)
                    {
                        return Json(new { isError = false, msg = "Intake registration successful. Your account is approved — you can log in now." });
                    }
                    return Json(new { isError = true, msg = "Unable to register" });
                }
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public IActionResult ScholarshipRegistration()
        {
            ViewBag.Departments = _dropdownHelper.DropdownOfScholarshipDepartments();
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> ScholarshipRegistration(string userDetails, string refLink)
        {
            if (userDetails != null)
            {
                var appUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewModel>(userDetails);
                if (appUserViewModel != null)
                {
                    var checkEmail = await _userHelper.FindByEmailAsync(appUserViewModel.Email).ConfigureAwait(false);
                    if (checkEmail != null)
                    {
                        return Json(new { isError = true, msg = "Email Already Exists" });
                    }
                    if (appUserViewModel.DepartmentId == 0)
                    {
                        return Json(new { isError = true, msg = "Please select a scholarship department" });
                    }
                    var selectedDepartment = _context.Departments.FirstOrDefault(d =>
                        d.Id == appUserViewModel.DepartmentId && d.Active && !d.Deleted && d.IsUnderScholarship);
                    if (selectedDepartment == null)
                    {
                        return Json(new { isError = true, msg = "Please select a valid scholarship department" });
                    }
                    if (appUserViewModel.Password != appUserViewModel.ConfirmPassword)
                    {
                        return Json(new { isError = true, msg = "Password and Confirm password do not match" });
                    }
                    if (appUserViewModel.Password.Length < 8)
                    {
                        return Json(new { isError = true, msg = "Password must be from 8 characters" });
                    }

                    var createStudent = await _userHelper.RegisterScholarshipStudent(appUserViewModel, refLink).ConfigureAwait(false);
                    if (createStudent)
                    {
                        return Json(new { isError = false, msg = "Scholarship registration successful. Check your email for further details." });
                    }
                    return Json(new { isError = true, msg = "Unable to register" });
                }
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public IActionResult EvaluateCredentials(string userId)
        {
            if (userId != null)
            {
                var model = new ApplicationUserViewModel
                {
                    Id = userId,
                };
                return View(model);
            }
            return RedirectToAction("Error", "Home");
        }

        [HttpPost]
        public async Task<JsonResult> EvaluateUserDetails(string UserId, string passport,
            string transcript, string highSchCert, string waecScratchCard, string anyRelevantCert)
        {
            if (UserId != null && passport != null && transcript != null && highSchCert != null &&
                waecScratchCard != null && anyRelevantCert != null)
            {
                var saveEvaluationDetails = await _userHelper.SaveStudentEvaluationDetails(UserId, passport, transcript, highSchCert, waecScratchCard, anyRelevantCert).ConfigureAwait(false);
                if (saveEvaluationDetails != null)
                {
                    var response = await _paymentHelper.CreateStudentPayment(saveEvaluationDetails.UserId, saveEvaluationDetails?.Users).ConfigureAwait(false);
                    if (response != null)
                    {
                        return Json(new { isError = false, data = response.data.authorization_url, msg = "Evaluation Details saved. Click ok to continue your payment" });
                    }
                }
                return Json(new
                {
                    isError = true,
                    msg = "Failed to make payments. " +
                "If issue persists, contact the admin ..."
                });
            }
            return Json(new { isError = true, msg = "Network Error" });
        }


        //[HttpPost]
        //public IActionResult EvaluateUserDetails([FromBody] EvaluationDetails model)
        //{
        //    if (model != null)
        //    {
        //        var saveEvaluationDetails = _userHelper.SaveStudentEvaluationDetails(model);
        //        if (saveEvaluationDetails != null)
        //        {
        //            var response = _paymentHelper.CreateStudentPayment(saveEvaluationDetails.UserId, saveEvaluationDetails?.Users);
        //            if (response != null)
        //            {
        //                return Json(new { isError = false, data = response.data.authorization_url, msg = "Evaluation Details saved. Click ok to continue your payment" });
        //            }
        //        }
        //        return Json(new
        //        {
        //            isError = true,
        //            msg = "Failed to make payments. " +
        //        "If issue persists, contact the admin ..."
        //        });
        //    }
        //    return Json(new { isError = true, msg = "Network Error" });
        //}


        [AllowAnonymous]
        public async Task<IActionResult> PaystackResponseFeedback(PayStack paystack)
        { 
            var paystackResponse = await _paystackHelper.VerifyPayment(paystack).ConfigureAwait(false);
            
            //var user = await _userHelper.FindByUserNameAsync(User?.Identity?.Name).ConfigureAwait(false);
            var getUserEmail = paystackResponse.data.customer.email;
            if (paystackResponse != null && getUserEmail != null)
            {
                TempData["Message"] = "Payment Successful. Visit your email to see your payment confirmation and continue to login";

                //_emailHelper.AfterPaymentEmailers(user);
                _userHelper.SendPaymentCompletionEmail(getUserEmail);
            }
            return RedirectToAction("Login", "Account");
        }


        [HttpGet]
        public IActionResult Careers()
        {
            ViewBag.Departments = _dropdownHelper.DropdownOfDepartments();
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> StaffRegistration(string userDetails, string staffPosition, string appLetter, string validId, string resume)
        {
            if (userDetails != null && appLetter != null && validId != null && resume != null)
            {
                var appUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewModel>(userDetails);
                if (appUserViewModel != null)
                {
                    var checkEmail = await _userHelper.FindByEmailAsync(appUserViewModel.Email).ConfigureAwait(false);
                    if (checkEmail != null)
                    {
                        return Json(new { isError = true, msg = "Email Already Exists" });
                    }

                    string linkToClick = HttpContext.Request.Scheme.ToString() + "://" +
                        HttpContext.Request.Host.ToString() + "/AcademicStaff/EvaluateCredentials?userId=";

                    var createStaff = await _userHelper.RegStaff(appUserViewModel, staffPosition, appLetter, validId, resume, linkToClick).ConfigureAwait(false);
                    if (createStaff)
                    {
                        return Json(new { isError = false, msg = "Application successful. Check your email and follow the instructions to complete your evaluation." });
                    }
                }
                return Json(new { isError = true, msg = "Unable to register" });
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public JsonResult GetCoverLetter(int Id)
        {
            if (Id > 0)
            {
                var coverLetter = _userHelper.GetCoverLetter(Id);
                if (coverLetter != null)
                {
                    return Json(new { isError = false, data = coverLetter });
                }
                return Json(new { isError = true, msg = "Unable To Get Cover Letter" });
            }
            return Json(new { isError = true, msg = "Network Error" });
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ApplicationUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                OtherName = user.OtherName,
                Email = user.Email,
                Phonenumber = user.PhoneNumber,
                Country = user.Country,
                State = user.State,
                Address = user.Address,
                DOB = user.DOB,
            };

            var userRoles = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
            ViewBag.UserRole = userRoles.FirstOrDefault() ?? string.Empty;

            return View(model);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ApplicationUserViewModel model)
        {
            var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (model == null)
            {
                TempData["ProfileError"] = "Unable to update profile.";
                return RedirectToAction(nameof(EditProfile));
            }

            user.FirstName = model.FirstName?.Trim();
            user.LastName = model.LastName?.Trim();
            user.OtherName = model.OtherName?.Trim();
            user.PhoneNumber = model.Phonenumber?.Trim();
            user.Country = model.Country?.Trim();
            user.State = model.State?.Trim();
            user.Address = model.Address?.Trim();
            user.DOB = model.DOB;
            user.DateModified = DateTime.Now;

            // Email must not be changed from profile screen.
            model.Email = user.Email;

            var updatedUser = await _userManager.UpdateAsync(user).ConfigureAwait(false);
            if (updatedUser.Succeeded)
            {
                TempData["ProfileSuccess"] = "Profile updated successfully.";
            }
            else
            {
                TempData["ProfileError"] = "Failed to update profile. Please try again.";
            }

            return RedirectToAction(nameof(EditProfile));
        }

        [HttpPost]
        public async Task<JsonResult> Login(string email, string password)
        {
            if (email != null && password != null)
            {
                var filterSpace = email.Replace(" ", "");
                var url = "";
                var existingUser = _userHelper.FindByEmailAsync(filterSpace).Result;
                if (existingUser != null) 
                {
                    var userRole = await _userManager.GetRolesAsync(existingUser).ConfigureAwait(false);
                    if (userRole.FirstOrDefault().ToLower().Contains("superadmi"))
                    {
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/SuperAdmin/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("academicstaff"))
                    {
                        var staffIsApproved = _userHelper.CheckIfStaffIsApproved(email);
                        if (!staffIsApproved)
                        {
                            return Json(new { isError = true, msg = "Your application has not been approved yet" });
                        }
                        
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/AcademicStaff/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("humanresource"))
                    {
                        var staffIsApproved = _userHelper.CheckIfStaffIsApproved(email);
                        if (!staffIsApproved)
                        {
                            return Json(new { isError = true, msg = "Your application has not been approved yet" });
                        }
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/AcademicStaff/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("admissionofficer"))
                    {
                        var staffIsApproved = _userHelper.CheckIfStaffIsApproved(email);
                        if (!staffIsApproved)
                        {
                            return Json(new { isError = true, msg = "Your application has not been approved yet" });
                        }
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/AcademicStaff/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("librarianofficer"))
                    {
                        var staffIsApproved = _userHelper.CheckIfStaffIsApproved(email);
                        if (!staffIsApproved)
                        {
                            return Json(new { isError = true, msg = "Your application has not been approved yet" });
                        }
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/Librarian/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("accountofficer"))
                    {
                        var staffIsApproved = _userHelper.CheckIfStaffIsApproved(email);
                        if (!staffIsApproved)
                        {
                            return Json(new { isError = true, msg = "Your application has not been approved yet" });
                        }
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/AcademicStaff/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                    if (userRole.FirstOrDefault().ToLower().Contains("tertiarystudent"))
                    {
                        var checkIfUserIsStudent = _userHelper.CheckIfUserIsStudent(email);
                        if (!checkIfUserIsStudent)
                        {
                            return Json(new { isError = true, msg = "You application has not been approved yet" });
                        }
                        var checkIfSuspended = _userHelper.CheckIfUserIsSuspended(email);
                        if (checkIfSuspended)
                        {
                            return Json(new { isError = true, msg = "You are still under suspension. Login when your suspension period expires" });
                        }
                        var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                        if (PasswordSignIn.Succeeded)
                        {
                            url = "/Student/Index";
                            return Json(new { isError = false, dashboard = url });
                        }
                    }
                }
                return Json(new { isError = true, msg = "Account does not exist, contact admin" });

                //this was the previous login logic
                //var PasswordSignIn = await _signInManager.PasswordSignInAsync(existingUser, password, true, true).ConfigureAwait(false);
                //if (PasswordSignIn.Succeeded)
                //{
                //    var userRole = await _userManager.GetRolesAsync(existingUser).ConfigureAwait(false);
                //    if (userRole.FirstOrDefault().ToLower().Contains("TertiaryStudent"))
                //    {
                //        url = "/Student/Index";
                //    }
                //    if (userRole.FirstOrDefault().ToLower().Contains("SuperAdmin"))
                //    {
                //        url = "/SuperAdmin/Index";
                //    }
                //    if (userRole.FirstOrDefault().ToLower().Contains("humanresource"))
                //    {
                //        url = "/HumanResource/Index";
                //    }
                //    if (userRole.FirstOrDefault().ToLower().Contains("staff"))
                //    {
                //        url = "/AcademicStaff/Index";
                //    }
                //    if (userRole.FirstOrDefault().ToLower().Contains("admissionofficer"))
                //    {
                //        url = "/AdmissionOAfficer/Index";
                //    }
                //    return Json(new { isError = false, dashboard = url });
                //}
            }
            return Json(new { isError = true, msg = "Username and Password Required" });
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> ForgotPassword(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Json(new { isError = true, msg = "Please enter your registered email address." });
                }

                var filterSpace = email.Trim().Replace(" ", "");
                var user = await _userHelper.FindByEmailAsync(filterSpace).ConfigureAwait(false);
                if (user == null || user.Deactivated)
                {
                    return Json(new { isError = true, msg = "Email is not found. Please use the email you registered with." });
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user).ConfigureAwait(false);
                var callbackUrl =
                    $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}" +
                    $"/Account/ResetPassword?userId={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";

                string subject = "Reset Your Emus Institute Password";
                string message =
                    $"Hello <b>{user.FirstName} {user.LastName}</b>,<br/><br/>" +
                    "We received a request to reset your password.<br/><br/>" +
                    "Click the button below to create a new password. This link can only be used once.<br/><br/>" +
                    $"<a href='{callbackUrl}' target='_blank'>" +
                    "<button style='color:white; background-color:#06BBCC; padding:12px; border:1px solid #06BBCC;'>Reset Password</button>" +
                    "</a><br/><br/>" +
                    "If you did not request this, you can ignore this email.<br/><br/>" +
                    "Warm regards,<br/>Emus Institute Team";

                _emailService.SendEmail(user.Email!, subject, message);

                return Json(new
                {
                    isError = false,
                    msg = "A password reset link has been sent to your email. Please check your inbox and follow the instructions."
                });
            }
            catch (Exception ex)
            {
                return Json(new { isError = true, msg = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                ViewBag.Error = "This password reset link is invalid or incomplete.";
                return View(new ResetPasswordViewModel());
            }

            var user = await _userManager.FindByIdAsync(userId).ConfigureAwait(false);
            if (user == null || user.Deactivated)
            {
                ViewBag.Error = "This password reset link is invalid or the account was not found.";
                return View(new ResetPasswordViewModel());
            }

            return View(new ResetPasswordViewModel
            {
                UserId = userId,
                Email = user.Email ?? string.Empty,
                Token = token
            });
        }

        [HttpPost]
        public async Task<JsonResult> ResetPassword(string userId, string token, string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                {
                    return Json(new { isError = true, msg = "This password reset link is invalid." });
                }

                if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
                {
                    return Json(new { isError = true, msg = "Please enter and confirm your new password." });
                }

                if (password != confirmPassword)
                {
                    return Json(new { isError = true, msg = "Password and Confirm password do not match." });
                }

                if (password.Length < 8)
                {
                    return Json(new { isError = true, msg = "Password must be from 8 characters." });
                }

                var user = await _userManager.FindByIdAsync(userId).ConfigureAwait(false);
                if (user == null || user.Deactivated)
                {
                    return Json(new { isError = true, msg = "Email is not found. Please use the email you registered with." });
                }

                var result = await _userManager.ResetPasswordAsync(user, token, password).ConfigureAwait(false);
                if (!result.Succeeded)
                {
                    var errorMsg = result.Errors.FirstOrDefault()?.Description
                        ?? "Unable to reset password. The link may have expired. Please request a new one.";
                    return Json(new { isError = true, msg = errorMsg });
                }

                user.Password = password;
                user.DateModified = DateTime.Now;
                await _userManager.UpdateAsync(user).ConfigureAwait(false);

                SendPasswordChangedConfirmationEmail(user);

                return Json(new
                {
                    isError = false,
                    msg = "Your password has been changed successfully. You can now log in with your new password."
                });
            }
            catch (Exception ex)
            {
                return Json(new { isError = true, msg = ex.Message });
            }
        }

        private void SendPasswordChangedConfirmationEmail(ApplicationUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            var loginUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}/Account/Login";
            string subject = "Password Changed Successfully";
            string message =
                $"Hello <b>{user.FirstName} {user.LastName}</b>,<br/><br/>" +
                "Your Emus Institute account password was changed successfully.<br/><br/>" +
                "If you made this change, you can log in with your new password using the button below.<br/><br/>" +
                $"<a href='{loginUrl}' target='_blank'>" +
                "<button style='color:white; background-color:#06BBCC; padding:12px; border:1px solid #06BBCC;'>Login</button>" +
                "</a><br/><br/>" +
                "If you did not change your password, please contact support immediately or use Forgot Password again.<br/><br/>" +
                "Warm regards,<br/>Emus Institute Team";

            _emailService.SendEmail(user.Email, subject, message);
        }
    }
}
