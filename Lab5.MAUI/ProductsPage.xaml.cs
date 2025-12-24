using Lab5.MAUI.ViewModels;
using Lab5.MAUIData.Models;

namespace Lab5.MAUI;

public partial class ProductsPage : ContentPage, IQueryAttributable
{
    public ProductsPage(ProductsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Basket", out var basketObj))
        {
            var vm = (ProductsPageViewModel)BindingContext;

            vm.Basket = basketObj as Basket;
        }
    }
}
