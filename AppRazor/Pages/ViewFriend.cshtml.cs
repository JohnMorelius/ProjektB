using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        readonly IFriendsService _service;
        readonly IPetsService _petsService;

        public ViewFriendModel(IFriendsService service, IPetsService petsService)
        {
            _service = service;
            _petsService = petsService;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        public IFriend Friend { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var response = await _service.ReadFriendAsync(Id, false);
            Friend = response.Item;

            return Page();
        }

        public async Task<IActionResult> OnPostDeletePetAsync(Guid selectedId)
        {
            await _petsService.DeletePetAsync(selectedId);

            return RedirectToPage(new { id = Id });
        }

        public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid selectedId)
        {
            var response = await _service.ReadFriendAsync(Id, false);
            var friendDto = new FriendCuDto(response.Item);

            friendDto.QuotesId.Remove(selectedId);
            await _service.UpdateFriendAsync(friendDto);

            return RedirectToPage(new { id = Id });
        }
    }
}