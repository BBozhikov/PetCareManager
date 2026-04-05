using PetCareManager.Core.ViewModels;
using System.Collections.Generic;

namespace PetCareManager.Core.Filters
{
    public enum FilterInputType
    {
        Text,
        Number,
        Decimal,
        Date,
        Enum
    }

    public class FilterField : BaseViewModel // just to delete automatically when pressing the button
    {
        private object? _value;
        public string PropertyName { get; set; } = string.Empty;
        public string DisplayName {  get; set; } = string.Empty;
        public FilterInputType InputType { get; set; }
        public object? Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }
        public List<string>? Options { get; set; }
    }


    public class SearchRequest
    {
        public List<FilterField> Filters { get; set; } = new();
    }
}