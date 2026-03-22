using System.ComponentModel.DataAnnotations;

namespace DALTW.Models.ViewModels
{
    public class UserProfileViewModel
    {
        [Required(ErrorMessage = "Họ và tên là bắt buộc")]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Địa chỉ là bắt buộc để giao hàng")]
        public string? Address { get; set; }
    }
}
