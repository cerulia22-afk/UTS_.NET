using System.ComponentModel.DataAnnotations;

namespace UTS_IF133_1003240046.Dtos;

public class UpdateProductDto
{
    [Required(ErrorMessage = "Code produk wajib diisi.")]
    [StringLength(20, ErrorMessage = "Code produk maksimal 20 karakter.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name produk wajib diisi.")]
    [StringLength(100, ErrorMessage = "Name produk maksimal 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price harus lebih besar dari 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock tidak boleh negatif.")]
    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;
}
