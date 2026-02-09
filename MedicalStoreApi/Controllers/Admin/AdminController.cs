using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalStoreApi.Model;

[ApiController]
[Route("api/admin")]
public class AdminAuthController : ControllerBase
{
	private readonly AppDbContext _context;

	public AdminAuthController(AppDbContext context)
	{
		_context = context;
	}

	// ✅ ADMIN LOGIN (NO HASH)
	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] AdminUser request)
	{
		if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
		{
			return BadRequest(new { message = "Username and Password required" });
		}

		var admin = await _context.AdminUser
			.FirstOrDefaultAsync(x =>
				x.Username == request.Username &&
				x.Password == request.Password);

		if (admin == null)
		{
			return Unauthorized(new { message = "Invalid Username or Password" });
		}

		return Ok(new
		{
			admin.AdminId,
			admin.Username,
			message = "Login successful"
		});
	}
}
