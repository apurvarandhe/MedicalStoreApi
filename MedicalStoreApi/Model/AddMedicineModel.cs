using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalStoreApi.Model
{
	[Table("Category")]   // 🔴 VERY IMPORTANT
	public class Category
	{
		[Key]
		public int CategoryId { get; set; }

		[Required]
		public string CategoryName { get; set; }

		public DateTime CreatedAt { get; set; }
	}
	public class SubCategory
	{
		public int SubCategoryId { get; set; }
		public int CategoryId { get; set; }
		public string SubCategoryName { get; set; } = null!;
		public DateTime CreatedAt { get; set; }
	}
	public class AddSubCategoryDto
	{
		public int CategoryId { get; set; }
		public string SubCategoryName { get; set; } = null!;
	}
	public class MedicineSearchDto
	{
		public int MedicineId { get; set; }
		public string MedicineCode { get; set; }
		public string MedicineName { get; set; }
		public string CategoryName { get; set; }
		public string SubCategoryName { get; set; }
		public string CompanyName { get; set; }
		public decimal Price { get; set; }
		public int Stock { get; set; }
	}

	public class AddCategoryDto
	{
		public string CategoryName { get; set; }
	}

	[Table("Medicine")]
	public class Medicine
	{
		public int MedicineId { get; set; }

		public string MedicineCode { get; set; } = null!;
		public string MedicineName { get; set; } = null!;
		public int CategoryId { get; set; }
		public int SubCategoryId { get; set; }
		public string CompanyName { get; set; } = null!;
		public DateTime ManufacturingDate { get; set; }
		public DateTime ExpiryDate { get; set; }
		public decimal Price { get; set; }
		public int Stock { get; set; }
		public DateTime CreatedAt { get; set; }
		public Category Category { get; set; }
    public SubCategory SubCategory { get; set; }
	}
	public class LowStockMedicineDto
	{
		public int MedicineId { get; set; }
		public string MedicineCode { get; set; }
		public string MedicineName { get; set; }
		public string CompanyName { get; set; }
		public int Stock { get; set; }
		public DateTime ExpiryDate { get; set; }
	}

	public class AddMedicineDto
	{
		public string MedicineCode { get; set; } = null!;
		public string MedicineName { get; set; } = null!;
		public int CategoryId { get; set; }
		public int SubCategoryId { get; set; }
		public string CompanyName { get; set; } = null!;
		public DateTime ManufacturingDate { get; set; }
		public DateTime ExpiryDate { get; set; }
		public decimal Price { get; set; }
		public int Stock { get; set; }
	}

}


