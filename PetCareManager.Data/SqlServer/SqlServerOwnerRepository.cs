using System.Linq;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using PetCareManager.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Data.SqlServer
{
    public class SqlServerOwnerRepository : IOwnerRepository
    {
        private readonly PetCareManagerDbContext _context;

        public SqlServerOwnerRepository(PetCareManagerDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Owner> Search(SearchRequest search)
        {
            IEnumerable<Owner> query = _context.Owners;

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
                else if (filter.PropertyName == "CreatedDate" && filter.Value is DateTime createdDate)
                {
                    query = query.Where(o => o.CreatedDate.Date == createdDate.Date);
                }

            }

            return query.ToList();
        }
    }
}
