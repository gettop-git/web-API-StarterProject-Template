using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record UserDTOGet(string FirstName, string LastName, string Email);
    public record UserDTOGetPost(string FirstName, string LastName, string Email,string password);
    public record UserDTOTo(string FirstName, string LastName, string Email,int Id);
}
