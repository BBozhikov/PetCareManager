using System;
using System.Collections.Generic;
using System.Linq;
using PetCareManager.Core.Enums;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using PetCareManager.Core.Interfaces;

namespace PetCareManager.Data.SqlServer
{
    public class SqlServerAppointmentRepository : IAppointmentsRepository
    {
        private readonly PetCareManagerDbContext _context;

        public SqlServerAppointmentRepository(PetCareManagerDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Appointment> Search(SearchRequest request)
        {
            IEnumerable<Appointment> query = _context.Appointments;

            foreach (var filter in request.Filters)
            {
                if (filter.Value == null || string.IsNullOrWhiteSpace(filter.Value.ToString()))
                    continue;

                if (filter.PropertyName == "AppointmentDate" && filter.Value is DateTime appointmentDate)
                {
                    query = query.Where(a => a.AppointmentDate.Date == appointmentDate.Date);
                }

                if (filter.PropertyName == "Reason" && filter.Value is string reason)
                {
                    query = query.Where(
                        a => !string.IsNullOrWhiteSpace(a.Reason) &&
                        a.Reason.Contains(reason, StringComparison.OrdinalIgnoreCase));
                }

                if (filter.PropertyName == "VetName" && filter.Value is string vetName)
                {
                    query = query.Where(
                        a => !string.IsNullOrWhiteSpace(a.VetName) &&
                        a.VetName.Contains(vetName, StringComparison.OrdinalIgnoreCase));
                }

                if (filter.PropertyName == "Status" && filter.Value is string statusText &&
                    Enum.TryParse<AppointmentStatus>(statusText, out var status))
                {
                    query = query.Where(a => a.Status == status);
                }
            }

            return query.ToList();
        }
    }
}