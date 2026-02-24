using System.ComponentModel;

namespace RestaurantManagementApp.WinForms.ViewModels
{
    public class CategoryManagementViewModel : BaseViewModel
    {
        private BindingList<CategoryViewModel> _categories = new BindingList<CategoryViewModel>();
        private CategoryViewModel? _selectedCategory;

        public BindingList<CategoryViewModel> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        public CategoryViewModel? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }
    }
}
