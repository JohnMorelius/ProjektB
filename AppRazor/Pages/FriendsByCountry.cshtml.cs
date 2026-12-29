using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendsByCountryModel : PageModel
    {
        readonly IAdminService _service;

        public FriendsByCountryModel(IAdminService service)
        {
            _service = service;
        }

        public List<GstUsrInfoFriendsDto> FriendsByCountry { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var info = await _service.GuestInfoAsync();

            FriendsByCountry = info.Item.Friends
                .Where(f => f.Country != null && f.City == null)
                .ToList();

            return Page();
        }
    }
}