using RestaurantManagementApp.WinForms.ViewModels;

namespace RestaurantManagementApp.WinForms.Views
{
    public interface ICatalogView
    {
        void SetViewModel(CatalogViewModel viewModel);
        void ShowBusy(bool isBusy);
    }
}
