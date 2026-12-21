using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    
    
        public record OrderItemDTORequest(int ProductId, int Quantity);
        public record OrderItemDTOResponse(string ProductName, int Quantity);
    
}
