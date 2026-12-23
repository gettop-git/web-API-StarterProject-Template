using System.ComponentModel.DataAnnotations;

namespace Entities
{
    //This type has a Password: is it only a login request? A DTO that carries a Password should be a request DTO and should not be returned to the client
    public class Userin
    {
        [Required]
        public string Password { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
