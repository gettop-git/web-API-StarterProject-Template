using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    
    
        public record LogInUserDTO([EmailAddress] string Email, [Required] string Password);
    
}
