using System.Threading.Tasks;
using System.ComponentModel;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.WinForms.ViewModels;
using RestaurantManagementApp.WinForms.Views;
using AutoMapper;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.WinForms.Presenters
{
    public class CatalogPresenter
    {
        private readonly IItemService _itemService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private ICatalogView? _view;
        private int _currentPage = 1;
        private int _pageSize = 50;
        private int _totalCount = 0;

        public CatalogPresenter(IItemService itemService, IMapper mapper, IUnitOfWork uow)
        {
            _itemService = itemService;
            _mapper = mapper;
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        }

        public void BindView(ICatalogView view)
        {
            _view = view;
        }

        public async Task InitializeAsync()
        {
            if (_view == null) return;

            _view.ShowBusy(true);
            try
            {
                await LoadPagedAsync(_currentPage, _pageSize, null);
            }
            finally
            {
                _view.ShowBusy(false);
            }
        }

        public async Task LoadPagedAsync(int page = 1, int pageSize = 50, string? filter = null)
        {
            if (_view == null) return;
            _view.ShowBusy(true);
            try
            {
                _currentPage = page < 1 ? 1 : page;
                _pageSize = pageSize < 1 ? 10 : pageSize;

                var paged = await _itemService.GetPagedAsync(_currentPage, _pageSize);
                var dtos = paged.Items;
                _totalCount = paged.TotalCount;

                var items = _mapper.Map<List<ItemViewModel>>(dtos);
                var vm = new CatalogViewModel { Items = new BindingList<ItemViewModel>(items) };
                _view.SetViewModel(vm);
            }
            finally
            {
                _view.ShowBusy(false);
            }
        }

        public async Task RefreshAsync()
        {
            await InitializeAsync();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            if (_view == null) return false;
            _view.ShowBusy(true);
            try
            {
                var result = await _itemService.DeleteAsync(id);
                await _uow.SaveChangesAsync();
                await InitializeAsync();
                return result;
            }
            finally
            {
                _view.ShowBusy(false);
            }
        }

        public async Task<ItemViewModel?> CreateAsync(ItemViewModel vm)
        {
            if (vm == null) return null;
            if (_view != null) _view.ShowBusy(true);
            try
            {
                var createDto = _mapper.Map<RestaurantManagementApp.Application.DTOs.Catalog.CreateItemDto>(vm);
                var created = await _itemService.CreateAsync(createDto);
                await _uow.SaveChangesAsync();
                var createdVm = _mapper.Map<ItemViewModel>(created);
                if (_view != null) await InitializeAsync();
                return createdVm;
            }
            finally
            {
                if (_view != null) _view.ShowBusy(false);
            }
        }

        public async Task<ItemViewModel?> EditAsync(ItemViewModel vm)
        {
            if (vm == null) return null;
            if (_view != null) _view.ShowBusy(true);
            try
            {
                var updateDto = _mapper.Map<RestaurantManagementApp.Application.DTOs.Catalog.UpdateItemDto>(vm);
                var updated = await _itemService.UpdateAsync(updateDto);
                await _uow.SaveChangesAsync();
                var updatedVm = _mapper.Map<ItemViewModel>(updated);
                if (_view != null) await InitializeAsync();
                return updatedVm;
            }
            finally
            {
                if (_view != null) _view.ShowBusy(false);
            }
        }
    }
}
