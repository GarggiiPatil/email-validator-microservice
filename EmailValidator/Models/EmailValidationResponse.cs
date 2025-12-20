using System.Collections.Generic;

namespace EmailValidator.Models
{
    public class EmailValidationResponse
    {
        public string Email { get; set; }
        public bool IsValid { get; set; }
        public bool IsDeliverable { get; set; }
        public string Domain { get; set; }
        public List<string> Issues { get; set; } = new();
    }
}