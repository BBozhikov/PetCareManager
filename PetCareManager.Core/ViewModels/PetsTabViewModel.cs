using System.Collections.ObjectModel;
using System.Collections.Generic;
using PetCareManager.Core.Commands;
using PetCareManager.Core.Filters;
using PetCareManager.Core.Models;
using PetCareManager.Core.Interfaces;

namespace PetCareManager.Core.ViewModels
{
    public class PetsTabViewModel : BaseViewModel
    {

        private readonly IPetRepository _repository;

        public DynamicFiltersViewModel Filters { get; }
        public ObservableCollection<Pet> Results { get; } = new();

        public RelayCommands SearchCommand { get; }

        public PetsTabViewModel(IPetRepository repositroy)
        {
            _repository = repositroy;
            Filters = new DynamicFiltersViewModel();

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Name",
                DisplayName = "Name",
                InputType = FilterInputType.Text
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Species",
                DisplayName = "Species",
                InputType = FilterInputType.Enum,
                Options = new List<string> { "Dog", "Cat", "Bird", "Rabbit", "Other" }
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "Gender",
                DisplayName = "Gender",
                InputType = FilterInputType.Enum,
                Options = new List<string> { "Male", "Female" }
            });

            Filters.Fields.Add(new FilterField
            {
                PropertyName = "DateOfBirth",
                DisplayName = "Date Of Birth",
                InputType = FilterInputType.Date
            });

            //Filters.Fields.Add(new FilterField
            //{
            //    PropertyName = "OwnerName",
            //    DisplayName = "Owner Name",
            //    InputType = FilterInputType.Text
            //});

            SearchCommand = new RelayCommands(_ => Search());
        }

        private void Search()
        {
            var request = Filters.BuildSearchRequest();
            var results = _repository.Search(request);

            Results.Clear();

            foreach (var pet in results)
            {
                Results.Add(pet);
            }
        }
    }
}