using System;
using System.Threading.Tasks;
using AutoMapper;
using System.ComponentModel;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.WinForms.ViewModels;
using RestaurantManagementApp.WinForms.Views;
using RestaurantManagementApp.Application.DTOs.Catalog;

namespace RestaurantManagementApp.WinForms.Presenters
{
    public class CategoryPresenter
    {
        private readonly IItemCategoryService _categoryService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private ICategoryView? _view;
        private int _currentPage = 1;
        private int _pageSize = 100;
        private int _totalCount = 0;

        public CategoryPresenter(IItemCategoryService categoryService, IMapper mapper, IUnitOfWork uow)
        {
            _categoryService = categoryService;
            _mapper = mapper;
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        }

        public void BindView(ICategoryView view)
        {
            _view = view;
        }

        public async Task InitializeAsync()
        {
            if (_view == null) return;

            _view.ShowBusy(true);
            try
            {
                await LoadPagedAsync(_currentPage, _pageSize);
            }
            finally
            {
                _view.ShowBusy(false);
            }
        }

        public async Task LoadPagedAsync(int page = 1, int pageSize = 100)
        {
            if (_view == null) return;
            _view.ShowBusy(true);
            try
            {
                _currentPage = page < 1 ? 1 : page;
                _pageSize = pageSize < 1 ? 10 : pageSize;

                var paged = await _categoryService.GetPagedAsync(_currentPage, _pageSize);
                var dtos = paged.Items;
                _totalCount = paged.TotalCount;

                var categories = _mapper.Map<List<CategoryViewModel>>(dtos);
                var vm = new CategoryManagementViewModel 
                { 
                    Categories = new BindingList<CategoryViewModel>(categories) 
                };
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
                var result = await _categoryService.DeleteAsync(id);
                await _uow.SaveChangesAsync();
                await RefreshAsync();
                return result;
            }
            finally
            {
                _view.ShowBusy(false);
            }
        }

        public async Task<CategoryViewModel?> CreateAsync(CategoryViewModel vm)
        {
            // Allow calling without view (e.g., from dialog forms)
            if (vm == null) return null;
            
            if (_view != null) _view.ShowBusy(true);
            try
            {
                var createDto = _mapper.Map<CreateItemCategoryDto>(vm);
                var created = await _categoryService.CreateAsync(createDto);
                await _uow.SaveChangesAsync();
                
                var createdVm = _mapper.Map<CategoryViewModel>(created);
                
                // Only refresh if view is bound
                if (_view != null) await RefreshAsync();
                
                return createdVm;
            }
            finally
            {
                if (_view != null) _view.ShowBusy(false);
            }
        }

        public async Task<CategoryViewModel?> UpdateAsync(CategoryViewModel vm)
        {
            // Allow calling without view (e.g., from dialog forms)
            if (vm == null) return null;
            
            if (_view != null) _view.ShowBusy(true);
            try
            {
                var updateDto = _mapper.Map<UpdateItemCategoryDto>(vm);
                var updated = await _categoryService.UpdateAsync(updateDto);
                await _uow.SaveChangesAsync();
                var updatedVm = _mapper.Map<CategoryViewModel>(updated);
                
                // Only refresh if view is bound
                if (_view != null) await RefreshAsync();
                
                return updatedVm;
            }
            finally
            {
                if (_view != null) _view.ShowBusy(false);
            }
        }

        public async Task<CategoryViewModel?> GetByIdAsync(Guid id)
        {
            var dto = await _categoryService.GetByIdAsync(id);
            return dto == null ? null : _mapper.Map<CategoryViewModel>(dto);
        }
    }
}
