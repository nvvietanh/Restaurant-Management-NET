using System;

namespace RestaurantManagementApp.WinForms.ViewModels
{
    public class ItemViewModel : BaseViewModel
    {
        private Guid _id;
        private string _code = string.Empty;
        private string _name = string.Empty;
        private string? _description;
        private bool _isActive;
        private List<Guid> _categoryIds = new();
        private List<string> _categoryNames = new();
        private decimal? _currentPrice;
        private DateTime? _currentPriceEffectiveFrom;
        private string? _currency;

        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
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

        public List<Guid> CategoryIds
        {
            get => _categoryIds;
            set => SetProperty(ref _categoryIds, value);
        }

        public List<string> CategoryNames
        {
            get => _categoryNames;
            set => SetProperty(ref _categoryNames, value);
        }

        public decimal? CurrentPrice
        {
            get => _currentPrice;
            set => SetProperty(ref _currentPrice, value);
        }

        public DateTime? CurrentPriceEffectiveFrom
        {
            get => _currentPriceEffectiveFrom;
            set => SetProperty(ref _currentPriceEffectiveFrom, value);
        }

        public string? Currency
        {
            get => _currency;
            set => SetProperty(ref _currency, value);
        }

        public string CategoriesDisplay => CategoryNames != null && CategoryNames.Any() 
            ? string.Join("; ", CategoryNames) 
            : "";

        public string PriceDisplay => CurrentPrice.HasValue 
            ? $"{CurrentPrice.Value:N0} {Currency ?? "VND"}" 
            : "";
    }
}
