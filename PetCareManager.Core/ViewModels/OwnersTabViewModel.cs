using System.Collections.ObjectModel;
using PetCareManager.Core.Commands;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Interfaces;
using PetCareManager.Core.Models;

namespace PetCareManager.Core.ViewModels
{
    public class OwnersTabViewModel : BaseViewModel
    {

        private readonly IOwnerRepository _repository;

        public DynamicFiltersViewModel Filters { get; }
        public ObservableCollection<Owner> Results { get; } = new();

        public RelayCommands SearchCommand { get; }

        public OwnersTabViewModel(IOwnerRepository repository)
        {
            _repository = repository;
            Filters = new DynamicFiltersViewModel();

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "FirstName",
                DisplayName = "First Name",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "LastName",
                DisplayName = "Last Name",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Phone",
                DisplayName = "Phone",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "CreatedDate",
                DisplayName = "Created Date",
                InputType = FilterInputType.Date
            });

            SearchCommand = new RelayCommands(_ => Search());

        }

        private void Search()
        {
            var request = Filters.BuildSearchRequest();
            var results = _repository.Search(request);

            Results.Clear();
            foreach (var owner in results)
            {
                Results.Add(owner);
            }


        }

    }
}
