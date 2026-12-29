using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class EditAddressModel : PageModel
    {
        readonly IAddressesService _service;

        public EditAddressModel(IAddressesService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty(SupportsGet = true)]
        public Guid FriendId { get; set; }

        [BindProperty]
        public AddressInput Input { get; set; }

        public class AddressInput
        {
            [Required(ErrorMessage = "You must provide a street address.")]
            [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "StreetAddress can only contain letters (a-z), numbers (0-9), and spaces.")]
            public string StreetAddress { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "ZipCode has to be larger than zero")]
            public int ZipCode { get; set; }

            [Required(ErrorMessage = "You must provide a city.")]
            [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "City can only contain letters (a-z), numbers (0-9), and spaces.")]
            public string City { get; set; }

            [Required(ErrorMessage = "You must provide a country.")]
            [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Country can only contain letters (a-z), numbers (0-9), and spaces.")]
            public string Country { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var response = await _service.ReadAddressAsync(Id, false);
            var address = response.Item;

            Input = new AddressInput
            {
                StreetAddress = address.StreetAddress,
                ZipCode = address.ZipCode,
                City = address.City,
                Country = address.Country
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var response = await _service.ReadAddressAsync(Id, false);
            var addressDto = new AddressCuDto(response.Item);

            addressDto.StreetAddress = Input.StreetAddress;
            addressDto.ZipCode = Input.ZipCode;
            addressDto.City = Input.City;
            addressDto.Country = Input.Country;

            try
            {
                await _service.UpdateAddressAsync(addressDto);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }

            return RedirectToPage("/ViewFriend", new { id = FriendId });
        }
    }
}