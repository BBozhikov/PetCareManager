using PetCareManager.Core.Enums;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Interfaces;
using PetCareManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Data.Repositories
{
    public class PetRepository : IPetRepository
    {
        private readonly PetCareManagerDbContext _context;

        public PetRepository(PetCareManagerDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Pet> Search(SearchRequest request)
        {
            IQueryable<Pet> query = _context.Pets;

            foreach (var filter in request.Filters)
            {
                if (filter.Value == null || string.IsNullOrWhiteSpace(filter.Value.ToString()))
                    continue;
                //check later
                if (filter.PropertyName == "Name" && filter.Value is string name)
                {
                    query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));
                }
                else if (filter.PropertyName == "Species")
                {
                    var value = filter.Value.ToString()!;
                    if (Enum.TryParse<Species>(value, out var species))
                    {
                        query = query.Where(p => p.Species == species);
                    }
                }
                else if (filter.PropertyName == "Gender")
                {
                    var value = filter.Value.ToString()!;
                    if (Enum.TryParse<Gender>(value, out var gender) && Enum.IsDefined(gender))
                    {
                        query = query.Where(p => p.Gender == gender);
                    }
                }
                else if (filter.PropertyName == "DateOfBirth")
                {
                    var date = QueryHelpers.ExtractDate(filter.Value);
                    query = query.Where(p => p.DateOfBirth.HasValue &&
                                             p.DateOfBirth.Value.Date == date);
                }
            }

            return query.ToList();
        }
    }
}