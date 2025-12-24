using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Lab5.MAUI.ViewModels;
using Lab5.MAUIData.Interfaces;
using Lab5.MAUIData.Models;


namespace Lab5.MAUI.ViewModels
{
    public class ProductsPageViewModel : ViewModelBase
    {
        private readonly IDataRepository _dataRepository;

        public ProductsPageViewModel()
        {
        }

        public ProductsPageViewModel(IDataRepository dataRepository)
        {
            _dataRepository = dataRepository;

            DeleteCommand = new RelayCommand(DeleteProduct);
            DeleteConfirmCommand = new RelayCommand(ConfirmDeleteProduct);
            DeleteCancelCommand = new RelayCommand(CancelDeleteProduct);

            EditBasketCommand = new RelayCommand(EditBasketDetails);

            UpdateConfirmCommand = new RelayCommand(ConfirmUpdateBasket);
            UpdateCancelCommand = new RelayCommand(CancelUpdateBasket);

            ValidateCommand = new RelayCommand(ValidateBasket);

            IsEditEnabled = false;
            IsReadOnly = !IsEditEnabled;
        }

        /* =======================
           Basket
           ======================= */

        private Basket basket;
        public Basket Basket
        {
            get => basket;
            set
            {
                basket = value;

                IsDeleteEnabled = false;
                OnPropertyChanged();

                LoadData();
            }
        }

        /* =======================
           Products
           ======================= */

        private Product[] _products;
        public Product[] Products
        {
            get => _products;
            set
            {
                _products = value;
                OnPropertyChanged();
            }
        }

        public async Task LoadData()
        {
            var data = await _dataRepository.GetBasketProductAsync(Basket.Id);
            Products = data;
        }

        /* =======================
           Commands
           ======================= */

        public ICommand DeleteCommand { get; }
        public ICommand DeleteConfirmCommand { get; }
        public ICommand DeleteCancelCommand { get; }

        public ICommand EditBasketCommand { get; }

        public ICommand UpdateConfirmCommand { get; }
        public ICommand UpdateCancelCommand { get; }

        public ICommand ValidateCommand { get; }

        /* =======================
           Selection
           ======================= */

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();

                if (value is null) return;

                ProductSelected();
            }
        }

        private void ProductSelected()
        {
            IsDeleteEnabled = true;
        }

        /* =======================
           Delete product
           ======================= */

        public void DeleteProduct()
        {
            IsDeleteConfirmationVisible = true;
        }

        private async void ConfirmDeleteProduct()
        {
            await _dataRepository.DeleteProduct(Basket.Id, SelectedProduct.Id);

            IsDeleteConfirmationVisible = false;
            IsDeleteEnabled = false;

            await LoadData();
        }

        private void CancelDeleteProduct()
        {
            IsDeleteConfirmationVisible = false;
        }

        /* =======================
           Edit basket
           ======================= */

        public void EditBasketDetails()
        {
            IsEditEnabled = true;
            IsReadOnly = !IsEditEnabled;
        }

        private async void ConfirmUpdateBasket()
        {
            if (!IsBasketDataValid())
            {
                return;
            }

            await _dataRepository.UpdateBasketAsync(Basket);

            OnPropertyChanged(nameof(Basket));

            IsEditEnabled = false;
            IsReadOnly = !IsEditEnabled;
        }

        private void CancelUpdateBasket()
        {
            IsEditEnabled = false;
            IsReadOnly = !IsEditEnabled;
        }

        /* =======================
           Validation
           ======================= */

        private void ValidateBasket()
        {
            IsBasketDataValid();
        }

        private bool IsBasketDataValid()
        {
            IsBasketNumberInvalid = Basket.BasketNumber <= 0;
            IsBasketTypeInvalid = string.IsNullOrEmpty(Basket.BasketType);

            return !(IsBasketNumberInvalid || IsBasketTypeInvalid);
        }

        /* =======================
           UI flags
           ======================= */

        private bool _isDeleteEnabled;
        public bool IsDeleteEnabled
        {
            get => _isDeleteEnabled;
            set
            {
                _isDeleteEnabled = value;
                OnPropertyChanged();
            }
        }

        private bool _isDeleteConfirmationVisible;
        public bool IsDeleteConfirmationVisible
        {
            get => _isDeleteConfirmationVisible;
            set
            {
                _isDeleteConfirmationVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isEditEnabled;
        public bool IsEditEnabled
        {
            get => _isEditEnabled;
            set
            {
                _isEditEnabled = value;
                OnPropertyChanged();
            }
        }

        private bool _isReadOnly;
        public bool IsReadOnly
        {
            get => _isReadOnly;
            set
            {
                _isReadOnly = value;
                OnPropertyChanged();
            }
        }

        private bool _isBasketNumberInvalid;
        public bool IsBasketNumberInvalid
        {
            get => _isBasketNumberInvalid;
            set
            {
                _isBasketNumberInvalid = value;
                OnPropertyChanged();
            }
        }

        private bool _isBasketTypeInvalid;
        public bool IsBasketTypeInvalid
        {
            get => _isBasketTypeInvalid;
            set
            {
                _isBasketTypeInvalid = value;
                OnPropertyChanged();
            }
        }
    }
}
