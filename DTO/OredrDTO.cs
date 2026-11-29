using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record OrderDTOGet( DateTime date, int UserId, ICollection<OrderItemsDTO> OrderItems);
    public record OrderItemsDTO(string PrudoctName, int Qentity);
    public record OrderDTOCreate(ICollection<OrderItemsDTO> OrderItems, int UserId);
}
