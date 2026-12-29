using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendsInCountryModel : PageModel
    {
        readonly IAdminService _service;

        public FriendsInCountryModel(IAdminService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public string Country { get; set; }

        public List<GstUsrInfoFriendsDto> FriendsInCities { get; set; }
        public List<GstUsrInfoPetsDto> PetsInCities { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var info = await _service.GuestInfoAsync();

            FriendsInCities = info.Item.Friends
                .Where(f => f.Country == Country && f.City != null)
                .ToList();

            PetsInCities = info.Item.Pets
                .Where(p => p.Country == Country && p.City != null)
                .ToList();

            return Page();
        }

        public int NrPetsInCity(string city)
        {
            var pets = PetsInCities.FirstOrDefault(p => p.City == city);
            return pets?.NrPets ?? 0;
        }
    }
}