using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public interface IRatingRepository
    {
        Task AddRating(Rating rating);
    }
}
