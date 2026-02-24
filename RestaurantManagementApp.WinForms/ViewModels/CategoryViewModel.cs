using System;

namespace RestaurantManagementApp.WinForms.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private Guid _id;
        private string _itemCategoryCode = string.Empty;
        private string _itemCategoryName = string.Empty;
        private string? _description;
        private bool _isActive;
        private Guid? _parentCategoryId;
        private string? _parentCategoryName;

        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string ItemCategoryCode
        {
            get => _itemCategoryCode;
            set => SetProperty(ref _itemCategoryCode, value);
        }

        public string ItemCategoryName
        {
            get => _itemCategoryName;
            set => SetProperty(ref _itemCategoryName, value);
        }

        public string? Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        public Guid? ParentCategoryId
        {
            get => _parentCategoryId;
            set => SetProperty(ref _parentCategoryId, value);
        }

        public string? ParentCategoryName
        {
            get => _parentCategoryName;
            set => SetProperty(ref _parentCategoryName, value);
        }

        // Display property for DataGridView
        public string DisplayName => ItemCategoryName;
        public string StatusText => IsActive ? "Active" : "Inactive";
    }
}
