using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Lab5.MAUI.ViewModels;
using Lab5.MAUIData.Interfaces;
using Lab5.MAUIData.Models;

namespace MauiApp2.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        private readonly IDataRepository _dataRepository;

        public MainPageViewModel(IDataRepository dataRepository)
        {
            Title = "Loading ...";
            _dataRepository = dataRepository;

            LoadCommand = new RelayCommand(LoadData);
            SelectBasketCommand = new RelayCommand(ShowDetails);

            LoadData();
        }

        public async void ShowDetails()
        {
            var navigationParameter = new ShellNavigationQueryParameters
            {
                { "Basket", SelectedBasket }
            };

            await Shell.Current.GoToAsync("//ProductsPage", navigationParameter);
        }

        private string _title;

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        private Basket[] _baskets;

        public Basket[] Baskets
        {
            get
            {
                return _baskets;
            }
            set
            {
                _baskets = value;
                OnPropertyChanged();
            }
        }

        private Basket _selectedBasket;
        public Basket SelectedBasket
        {
            get
            {
                return _selectedBasket;
            }
            set
            {
                _selectedBasket = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadCommand { get; }

        public ICommand SelectBasketCommand { get; }

        public async void LoadData()
        {
            Title = "Loading ...";

            var data = await _dataRepository.GetBasketAsync();
            Baskets = data;
            Title = "Number of Baskets: " + data.Length;
        }
    }
}