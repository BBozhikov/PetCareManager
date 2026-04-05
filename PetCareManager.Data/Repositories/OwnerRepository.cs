using PetCareManager.Core.Filters;
using PetCareManager.Core.Interfaces;
using PetCareManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Data.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly PetCareManagerDbContext _context;

        public OwnerRepository(PetCareManagerDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Owner> Search(SearchRequest search)
        {
            IQueryable<Owner> query = _context.Owners; // its possible to make it IEnumerable

            foreach (var filter in search.Filters)
            {
                if (filter.Value == null || string.IsNullOrWhiteSpace(filter.Value.ToString()))
                    continue;

                if (filter.PropertyName == "FirstName")
                {
                    var value = filter.Value.ToString()!;
                    query = query.Where(o => o.FirstName.ToLower().Contains(value.ToLower()));
                }
                else if (filter.PropertyName == "LastName")
                {
                    var value = filter.Value.ToString()!;
                    query = query.Where(o => o.LastName.ToLower().Contains(value.ToLower()));
                }
                else if (filter.PropertyName == "Phone")
                {
                    var value = filter.Value.ToString()!;
                    query = query.Where(o => o.Phone.Contains(value));
                }
                else if (filter.PropertyName == "CreatedDate")
                {
                    var date = QueryHelpers.ExtractDate(filter.Value);
                    query = query.Where(o => o.CreatedDate.Date == date);
                }

            }

            return query.ToList();
        }
    }
}
