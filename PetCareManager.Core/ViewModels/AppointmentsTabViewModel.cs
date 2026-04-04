using System.Collections.ObjectModel;
using System.Collections.Generic;
using PetCareManager.Core.Commands;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using PetCareManager.Core.Interfaces;

namespace PetCareManager.Core.ViewModels
{
    public class AppointmentsTabViewModel : BaseViewModel
    {
        private readonly IAppointmentsRepository _repository;
        public DynamicFiltersViewModel Filters { get; }
        public ObservableCollection<Appointment> Results { get; } = new();

        public RelayCommands SearchCommand { get; }

        public AppointmentsTabViewModel(IAppointmentsRepository repository)
        {
            _repository = repository;
            Filters = new DynamicFiltersViewModel();

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "AppointmentDate",
                DisplayName = "Appointment Date",
                InputType = FilterInputType.Date
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Reason",
                DisplayName = "Reason",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "VetName",
                DisplayName = "Vet Name",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Status",
                DisplayName = "Status",
                InputType = FilterInputType.Enum,
                Options = new List<string> { "Scheduled", "Completed", "Cancelled" }
            });

            SearchCommand = new RelayCommands(_ => Search());
        }

        private void Search()
        {
            var request = Filters.BuildSearchRequest();
            var results =  _repository.Search(request);

            Results.Clear();

            foreach (var appointment in results)
            {
                Results.Add(appointment);
            }


        }
    }
}