using Budget.ViewModels;

namespace Budget;

public partial class MainPage : ContentPage
{
    private readonly DepensesViewModel _vm;

    public MainPage(DepensesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.ChargerCommand.ExecuteAsync(null);
    }
}
