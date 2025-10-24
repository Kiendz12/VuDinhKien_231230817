using System.ComponentModel.DataAnnotations;

public class VdkCatalog
{
    // Cần phải có using System.ComponentModel.DataAnnotations;
    [Key]
    public int vdkId { get; set; }

    [Required(ErrorMessage = "Tên danh mục không được để trống.")]
    public string vdkCateName { get; set; }

    [Required(ErrorMessage = "Giá không được để trống.")]
    [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng từ 100 đến 5000.")]
    public decimal vdkCatePrice { get; set; }

    [Required(ErrorMessage = "Số lượng không được để trống.")]
    [Range(100, 5000, ErrorMessage = "Số lượng phải nằm trong khoảng từ 100 đến 5000.")]
    public int vdkCateQty { get; set; }

    [Required(ErrorMessage = "Ảnh không được để trống.")]
    [RegularExpression(@"^.*\.(jpe?g|png|gif|tiff)$", ErrorMessage = "Chỉ chấp nhận đuôi: .jpg, .png, .gif, .tiff.")]
    public string vdkPicture { get; set; }

    public bool vdkCateActive { get; set; }

    // Property chỉ đọc để tính Thành tiền
    public decimal vdkThanhTien => vdkCatePrice * vdkCateQty;
}