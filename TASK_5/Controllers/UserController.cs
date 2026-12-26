using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TASK_5.DTO_s.USER_DTO;
using TASK_5.Services;

namespace TASK_5.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class UsersController : Controller
    {
        private readonly UserService _service;

        public UsersController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _service.GetUsersAsync();

            return View(users);
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateBlockStatus(
            [FromBody] UpdateBlockStatusDto dto)
        {
            if (dto?.UserIds == null ||
                dto.UserIds.Count == 0 || !ModelState.IsValid)
            {
                return BadRequest();
            }

            int count = await _service.UpdateBlockStatusAsync(dto);

            TempData["Success"] = dto.IsBlocked
                ? $"{count} user(s) blocked."
                : $"{count} user(s) unblocked.";

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(
            [FromBody] SelectedUsersDto dto)
        {
            if (dto?.UserIds == null ||
                dto.UserIds.Count == 0 || !ModelState.IsValid)
            {
                return BadRequest();
            }

            int count = await _service.DeleteAsync(dto);

            TempData["Success"] = $"{count} user(s) deleted.";

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUnverified()
        {
            int count = await _service.DeleteUnverifiedAsync();

            TempData["Success"] =
                $"{count} unverified user(s) deleted.";

            return Ok();
        }
    }
}