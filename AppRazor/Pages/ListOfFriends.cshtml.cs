using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IAddressesService _service;

        public ListOfFriendsModel(IAddressesService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public string Filter { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public int PageNr { get; set; } = 0;

        public int PageSize { get; set; } = 10;

        public List<IAddress> Addresses { get; set; }
        public int NrOfAddresses { get; set; }
        public int PageCount { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var response = await _service.ReadAddressesAsync(UseSeeds, false, Filter?.ToLower(), PageNr, PageSize);

            Addresses = response.PageItems;
            NrOfAddresses = response.DbItemsCount;
            PageCount = response.PageCount;

            return Page();
        }
    }
}