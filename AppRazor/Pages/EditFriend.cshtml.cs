using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class EditFriendModel : PageModel
    {
        readonly IFriendsService _service;

        public EditFriendModel(IFriendsService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public FriendInput Input { get; set; }

        public class FriendInput
        {
            [Required(ErrorMessage = "You must provide a first name.")]
            [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "First name can only contain letters (a-z), numbers (0-9), and spaces.")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "You must provide a last name.")]
            [RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Last name can only contain letters (a-z), numbers (0-9), and spaces.")]
            public string LastName { get; set; }

            [Required(ErrorMessage = "You must provide an email.")]
            [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email has to be a valid email address.")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var response = await _service.ReadFriendAsync(Id, false);
            var friend = response.Item;

            Input = new FriendInput
            {
                FirstName = friend.FirstName,
                LastName = friend.LastName,
                Email = friend.Email
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var response = await _service.ReadFriendAsync(Id, false);
            var friendDto = new FriendCuDto(response.Item);

            friendDto.FirstName = Input.FirstName;
            friendDto.LastName = Input.LastName;
            friendDto.Email = Input.Email;

            await _service.UpdateFriendAsync(friendDto);

            return RedirectToPage("/ViewFriend", new { id = Id });
        }
    }
}