using System.ComponentModel.DataAnnotations;

namespace MedicalStoreApi.Model
{
	public class AdminUser
	{
		[Key]
		public int AdminId { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public DateTime CreatedAt { get; set; }
	}

}
