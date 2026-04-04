using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Core.Interfaces
{
    public interface IPetRepository
    {
        IEnumerable<Pet> Search(SearchRequest search);
    }
}
