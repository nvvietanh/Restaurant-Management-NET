using RestaurantManagementApp.WinForms.ViewModels;

namespace RestaurantManagementApp.WinForms.Views
{
    public interface ICategoryView
    {
        void SetViewModel(CategoryManagementViewModel viewModel);
        void ShowBusy(bool isBusy);
    }
}
