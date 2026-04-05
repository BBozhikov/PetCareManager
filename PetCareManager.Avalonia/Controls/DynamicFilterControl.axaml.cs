using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using PetCareManager.Core.Filters;
using PetCareManager.Core.ViewModels;
using System.Collections.Specialized;

namespace PetCareManager.Avalonia.Controls;

public partial class DynamicFilterControl : UserControl
{
    public DynamicFilterControl()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => RebuildFilters();
    }

    private StackPanel FiltersHostPanel => this.FindControl<StackPanel>("FiltersHost")!;

    private void RebuildFilters()
    {
        if (FiltersHostPanel == null) return;

        FiltersHostPanel.Children.Clear();

        if (DataContext is not DynamicFiltersViewModel vm) return;

        if (vm.Fields is INotifyCollectionChanged notifyCollection)
        {
            notifyCollection.CollectionChanged -= Fields_CollectionChanged;
            notifyCollection.CollectionChanged += Fields_CollectionChanged;
        }

        foreach (var field in vm.Fields)
            FiltersHostPanel.Children.Add(CreateFieldRow(field));
    }

    private void Fields_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => RebuildFilters();

    private Control CreateFieldRow(FilterField field)
    {
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("150,220"),
            Margin = new Thickness(0, 1)
        };

        var label = new TextBlock
        {
            Text = field.DisplayName,
            VerticalAlignment = VerticalAlignment.Center
        };

        Grid.SetColumn(label, 0);
        grid.Children.Add(label);

        var editor = CreateEditor(field);
        Grid.SetColumn(editor, 1);
        grid.Children.Add(editor);

        return grid;
    }

    private Control CreateEditor(FilterField field)
    {
        switch (field.InputType)
        {
            case FilterInputType.Text:
            case FilterInputType.Number:
            case FilterInputType.Decimal:
                var textBox = new TextBox();
                textBox.Bind(TextBox.TextProperty, new Binding("Value")
                { Source = field, Mode = BindingMode.TwoWay });
                return textBox;

            case FilterInputType.Date:
                var datePicker = new DatePicker();
                datePicker.Bind(DatePicker.SelectedDateProperty, new Binding("Value")
                { Source = field, Mode = BindingMode.TwoWay });
                return datePicker;

            case FilterInputType.Enum:
                var comboBox = new ComboBox { ItemsSource = field.Options };
                comboBox.Bind(ComboBox.SelectedItemProperty, new Binding("Value")
                { Source = field, Mode = BindingMode.TwoWay });
                return comboBox;

            default:
                var fallback = new TextBox();
                fallback.Bind(TextBox.TextProperty, new Binding("Value")
                { Source = field, Mode = BindingMode.TwoWay });
                return fallback;
        }
    }
}