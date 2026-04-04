using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Core.Interfaces
{
    public interface IOwnerRepository
    {
        IEnumerable<Owner> Search(SearchRequest search);
    }
}
