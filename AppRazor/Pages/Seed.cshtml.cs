using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace AppRazor.Pages
{
    public class SeedModel : PageModel
    {
        readonly IAdminService _service;

        public SeedModel(IAdminService service)
        {
            _service = service;
        }

        public int NrOfFriends { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please enter a number of friends to seed.")]
        public int FriendsToSeed { get; set; } = 100;

        [BindProperty]
        public bool RemoveSeed { get; set; } = true;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadNrOfFriendsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                if (RemoveSeed)
                {
                    await _service.RemoveSeedAsync(true);
                    await _service.RemoveSeedAsync(false);
                }
                await _service.SeedAsync(FriendsToSeed);

                return RedirectToPage();
            }

            await LoadNrOfFriendsAsync();
            return Page();
        }

        private async Task LoadNrOfFriendsAsync()
        {
            var info = await _service.GuestInfoAsync();
            NrOfFriends = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
        }
    }
}