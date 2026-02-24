using System.ComponentModel;

namespace RestaurantManagementApp.WinForms.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        private BindingList<ItemViewModel> _items = new BindingList<ItemViewModel>();
        private ItemViewModel? _selectedItem;

        public BindingList<ItemViewModel> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        public ItemViewModel? SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }
    }
}
