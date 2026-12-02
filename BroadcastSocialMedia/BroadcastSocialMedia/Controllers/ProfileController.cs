using BroadcastSocialMedia.Models;
using BroadcastSocialMedia.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BroadcastSocialMedia.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(
            UserManager<ApplicationUser> userManager, 
            IWebHostEnvironment webHostEnvironment
            )
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }



        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var viewModel = new ProfileIndexViewModel()
            {
                Name = user.Name ?? ""
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ProfileIndexViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            user.Name = viewModel.Name;

            await _userManager.UpdateAsync(user);

            return Redirect("/");
        }


        [HttpPost]
        public async Task <IActionResult> UpdateProfileImage(ProfileIndexViewModel viewModel)
        {
            string imageFile = _webHostEnvironment.ContentRootPath;
            imageFile += "\\wwwRoot\\profileImages\\";
            string fileName = Guid.NewGuid().ToString();
            imageFile += fileName;
            imageFile += Path.GetExtension(viewModel.ProfileImageFilePath.FileName);

            using (var stream = new FileStream(imageFile, FileMode.Create))
            {
                viewModel.ProfileImageFilePath.CopyTo(stream);
            }

            string filePath = fileName + Path.GetExtension(viewModel.ProfileImageFilePath.FileName);



            var user = await _userManager.GetUserAsync(User);

            user.ProfileImage = filePath;

            await _userManager.UpdateAsync(user);

            return Redirect("/");
        }

    }
}
