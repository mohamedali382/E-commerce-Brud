using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{
    public class Accounts
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int User_id { get; set; } 
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActivated { get; set; } = false; 
        public string ActivationToken { get; set; } = string.Empty; 
        public string Otp { get; set; } = string.Empty; 
        public DateTime? OtpExpiration { get; set; }
        public Users User { get; set; } 
    }
}