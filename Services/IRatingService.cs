using System;
using System.Collections.Generic;
using System.Text;

using Entities;

namespace Services
{
    public interface IRatingService
    {
        Task AddRating(Rating rating);
    }
}
