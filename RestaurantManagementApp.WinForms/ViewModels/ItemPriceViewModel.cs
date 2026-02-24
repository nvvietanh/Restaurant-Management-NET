using System;

namespace RestaurantManagementApp.WinForms.ViewModels
{
    public class ItemPriceViewModel : BaseViewModel
    {
        private Guid _id;
        private Guid _itemId;
        private decimal _price;
        private string _currency = "VND";
        private string? _priceType;
        private DateTime? _effectiveFrom;
        private DateTime? _effectiveTo;
        private bool _isActive = true;

        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public Guid ItemId
        {
            get => _itemId;
            set => SetProperty(ref _itemId, value);
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public string Currency
        {
            get => _currency;
            set => SetProperty(ref _currency, value);
        }

        public string? PriceType
        {
            get => _priceType;
            set => SetProperty(ref _priceType, value);
        }

        public DateTime? EffectiveFrom
        {
            get => _effectiveFrom;
            set => SetProperty(ref _effectiveFrom, value);
        }

        public DateTime? EffectiveTo
        {
            get => _effectiveTo;
            set => SetProperty(ref _effectiveTo, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        public string PriceDisplay => $"{Price:N0} {Currency}";
        
        public string EffectivePeriod
        {
            get
            {
                if (EffectiveFrom.HasValue && EffectiveTo.HasValue)
                    return $"{EffectiveFrom:yyyy-MM-dd} ~ {EffectiveTo:yyyy-MM-dd}";
                if (EffectiveFrom.HasValue)
                    return $"From {EffectiveFrom:yyyy-MM-dd}";
                if (EffectiveTo.HasValue)
                    return $"Until {EffectiveTo:yyyy-MM-dd}";
                return "No limit";
            }
        }
    }
}
