using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalStoreApi.Model;

namespace MedicalStoreApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AdminAuthController : ControllerBase
	{
		private readonly AppDbContext _context;

		public AdminAuthController(AppDbContext context)
		{
			_context = context;
		}
		[HttpPost("AddCategory")]
		public async Task<IActionResult> AddCategory([FromBody] AddCategoryDto model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.CategoryName))
				return BadRequest("Category name is required");

			var category = new Category
			{
				CategoryName = model.CategoryName,
				CreatedAt = DateTime.Now
			};

			_context.Categories.Add(category);
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Category added successfully",
				categoryId = category.CategoryId
			});
		}

		[HttpPut("EditCategory/{id}")]
		public async Task<IActionResult> EditCategory(int id, [FromBody] AddCategoryDto model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.CategoryName))
				return BadRequest("Category name is required");

			// 1️⃣ Existing category check
			var category = await _context.Categories.FindAsync(id);
			if (category == null)
				return NotFound("Category not found");

			// 2️⃣ Prevent duplicate category name
			var duplicate = await _context.Categories
				.AnyAsync(x => x.CategoryName == model.CategoryName && x.CategoryId != id);

			if (duplicate)
				return BadRequest("Category name already exists");

			// 3️⃣ Update fields
			category.CategoryName = model.CategoryName;
			// CreatedAt not updated

			// 4️⃣ Save changes
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Category updated successfully",
				categoryId = category.CategoryId
			});
		}

		[HttpPost("AddSubCategory")]
		public async Task<IActionResult> AddSubCategory([FromBody] AddSubCategoryDto model)
		{
			if (model == null)
				return BadRequest("Invalid data");

			// ✅ Category validation (VERY IMPORTANT)
			var categoryExists = await _context.Categories
				.AnyAsync(x => x.CategoryId == model.CategoryId);

			if (!categoryExists)
				return BadRequest("Invalid CategoryId");

			var subCategory = new SubCategory
			{
				CategoryId = model.CategoryId,
				SubCategoryName = model.SubCategoryName,
				CreatedAt = DateTime.Now
			};

			_context.SubCategory.Add(subCategory);
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "SubCategory added successfully",
				subCategoryId = subCategory.SubCategoryId
			});
		}
		[HttpPut("EditSubCategory/{id}")]
		public async Task<IActionResult> EditSubCategory(int id, [FromBody] AddSubCategoryDto model)
		{
			if (model == null)
				return BadRequest("Invalid data");

			// 1️⃣ Existing SubCategory check
			var subCategory = await _context.SubCategory.FindAsync(id);
			if (subCategory == null)
				return NotFound("SubCategory not found");

			// 2️⃣ Category validation (VERY IMPORTANT)
			var categoryExists = await _context.Categories
				.AnyAsync(x => x.CategoryId == model.CategoryId);

			if (!categoryExists)
				return BadRequest("Invalid CategoryId");

			// 3️⃣ Update fields
			subCategory.CategoryId = model.CategoryId;
			subCategory.SubCategoryName = model.SubCategoryName;
			// CreatedAt usually not updated

			// 4️⃣ Save changes
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "SubCategory updated successfully",
				subCategoryId = subCategory.SubCategoryId
			});
		}

		[HttpPost("AddMedicine")]
		public async Task<IActionResult> AddMedicine([FromBody] AddMedicineDto model)
		{
			if (model == null)
				return BadRequest("Invalid medicine data");

			var medicine = new Medicine
			{
				MedicineCode = model.MedicineCode,
				MedicineName = model.MedicineName,
				CategoryId = model.CategoryId,
				SubCategoryId = model.SubCategoryId,
				CompanyName = model.CompanyName,
				ManufacturingDate = model.ManufacturingDate,
				ExpiryDate = model.ExpiryDate,
				Price = model.Price,
				Stock = model.Stock,
				CreatedAt = DateTime.Now
			};

			_context.Medicines.Add(medicine);
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Medicine added successfully",
				medicineId = medicine.MedicineId
			});
		}

		[HttpGet("GetMedicineByCode/{medicineCode}")]
		public async Task<IActionResult> GetMedicineByCode(string medicineCode)
		{
			if (string.IsNullOrWhiteSpace(medicineCode))
				return BadRequest("Medicine code is required");

			var medicine = await _context.Medicines
				.Where(m => m.MedicineCode == medicineCode)
				.Select(m => new
				{
					m.MedicineId,
					m.MedicineCode,
					m.MedicineName,
					m.CategoryId,
					m.SubCategoryId,
					m.CompanyName,
					m.ManufacturingDate,
					m.ExpiryDate,
					m.Price,
					m.Stock,
					m.CreatedAt
				})
				.FirstOrDefaultAsync();

			if (medicine == null)
				return NotFound("Medicine not found");

			return Ok(medicine);
		}

		[HttpGet("GetAllMedicines")]
		public async Task<IActionResult> GetAllMedicines()
		{
			var medicines = await _context.Medicines
				.OrderByDescending(x => x.CreatedAt)
				.ToListAsync();

			return Ok(new
			{
				success = true,
				count = medicines.Count,
				data = medicines
			});
		}

		[HttpPut("EditMedicine/{id}")]
		public async Task<IActionResult> EditMedicine(int id, [FromBody] AddMedicineDto model)
		{
			if (model == null)
				return BadRequest("Invalid medicine data");

			// 1️⃣ Find the existing medicine by id
			var medicine = await _context.Medicines.FindAsync(id);
			if (medicine == null)
				return NotFound("Medicine not found");

			// 2️⃣ Update fields
			medicine.MedicineCode = model.MedicineCode;
			medicine.MedicineName = model.MedicineName;
			medicine.CategoryId = model.CategoryId;
			medicine.SubCategoryId = model.SubCategoryId;
			medicine.CompanyName = model.CompanyName;
			medicine.ManufacturingDate = model.ManufacturingDate;
			medicine.ExpiryDate = model.ExpiryDate;
			medicine.Price = model.Price;
			medicine.Stock = model.Stock;
			// CreatedAt is usually not updated

			// 3️⃣ Save changes
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Medicine updated successfully",
				medicineId = medicine.MedicineId
			});
		}
		[HttpGet("search")]
		public async Task<IActionResult> SearchMedicine(string query)
		{
			if (string.IsNullOrWhiteSpace(query))
				return Ok(new List<MedicineSearchDto>());

			query = query.ToLower();

			var result = await _context.Medicines
				.AsNoTracking() // 🔥 performance boost
				.Where(m =>
					m.MedicineCode.ToLower().Contains(query) ||
					m.MedicineName.ToLower().Contains(query) ||
					m.CompanyName.ToLower().Contains(query) ||
					m.Price.ToString().Contains(query) ||
					m.Category.CategoryName.ToLower().Contains(query) ||
					m.SubCategory.SubCategoryName.ToLower().Contains(query)
				)
				.Select(m => new MedicineSearchDto
				{
					MedicineId = m.MedicineId,
					MedicineCode = m.MedicineCode,
					MedicineName = m.MedicineName,
					CategoryName = m.Category.CategoryName,
					SubCategoryName = m.SubCategory.SubCategoryName,
					CompanyName = m.CompanyName,
					Price = m.Price,
					Stock = m.Stock
				})
				.Take(50) // 🔥 limit for fast result
				.ToListAsync();

			return Ok(result);
		}
		[HttpGet("low-stock")]
		public async Task<IActionResult> GetLowStockMedicines()
		{
			var medicines = await _context.Medicines
				.AsNoTracking() // 🚀 performance boost
				.Where(m => m.Stock < 5)
				.OrderBy(m => m.Stock)
				.Select(m => new LowStockMedicineDto
				{
					MedicineId = m.MedicineId,
					MedicineCode = m.MedicineCode,
					MedicineName = m.MedicineName,
					CompanyName = m.CompanyName,
					Stock = m.Stock,
					ExpiryDate = m.ExpiryDate
				})
				.ToListAsync();

			return Ok(medicines);
		}
	}
}

