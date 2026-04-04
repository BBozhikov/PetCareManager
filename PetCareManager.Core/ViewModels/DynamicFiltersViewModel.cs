using System.Collections.ObjectModel;
using System.Linq;
using PetCareManager.Core.Commands;
using PetCareManager.Core.Filters;

namespace PetCareManager.Core.ViewModels
{
    public class DynamicFiltersViewModel : BaseViewModel
    {
        public ObservableCollection<FilterField> Fields { get; set; } = new();

        public RelayCommands ClearCommand { get; }

        public DynamicFiltersViewModel()
        {
            ClearCommand = new RelayCommands(_ => ClearFilters());
        }

        private void ClearFilters()
        {
            foreach (var field in Fields)
            {
                field.Value = null;
            }
        }

        public SearchRequest BuildSearchRequest()
        {
            var request = new SearchRequest();

            var activeFilters = Fields
                .Where(f => f.Value != null && !string.IsNullOrWhiteSpace(f.Value.ToString()))
                .ToList();

            request.Filters.AddRange(activeFilters);

            return request;
        }
    }
}
