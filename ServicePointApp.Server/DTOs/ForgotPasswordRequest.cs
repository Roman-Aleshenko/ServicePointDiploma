using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class ForgotPasswordRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
