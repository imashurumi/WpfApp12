using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using WpfApp12.Context;
using WpfApp12.Models;

namespace WpfApp12.ViewModels
{
    public class MainViewModels : INotifyPropertyChanged
    {
        private readonly AppDbContext _context;

        public MainViewModels()
        {
            _context = new AppDbContext();

            _context.Database.EnsureCreated();

            LoadProducts();

            AddCommand = new RelayCommand(_ => AddProduct(), _ => CanAddOrUpdate());
            UpdateCommand = new RelayCommand(_ => UpdateProduct(), _ => SelectedProduct != null);
            DeleteCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);
            SortCommand = new RelayCommand(_ => SortProducts());
        }

        private string _productName = string.Empty;
        public string ProductName
        {
            get => _productName;
            set
            {
                _productName = value;
                OnPropertyChanged();
            }
        }

        private string _productPrice = string.Empty;
        public string ProductPrice
        {
            get => _productPrice;
            set
            {
                _productPrice = value;
                OnPropertyChanged();
            }
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();

                if (value != null)
                {
                    ProductName = value.Name;
                    ProductPrice = value.Price.ToString();
                }
                else
                {
                    ProductName = string.Empty;
                    ProductPrice = string.Empty;
                }
            }
        }

        private ObservableCollection<Product> _products = new();
        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SortCommand { get; }

        private bool _isPriceAscending = true;

        private void SortProducts()
        {
            var sorted = _isPriceAscending
                ? Products.OrderBy(p => p.Price).ToList()
                : Products.OrderByDescending(p => p.Price).ToList();

            Products.Clear();
            foreach (var product in sorted)
                Products.Add(product);

            _isPriceAscending = !_isPriceAscending;
        }
        private void LoadProducts()
        {
            var products = _context.Products.OrderBy(p => p.Id).ToList();
            Products.Clear();
            foreach (var product in products)
                Products.Add(product);
        }

        private bool CanAddOrUpdate()
        {
            return !string.IsNullOrWhiteSpace(ProductName) &&
                   decimal.TryParse(ProductPrice, out _);
        }

        private void AddProduct()
        {
            if (!decimal.TryParse(ProductPrice, out decimal price)) return;

            var product = new Product
            {
                Name = ProductName.Trim(),
                Price = price
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            Products.Add(product);
            ClearFields();
        }

        private void UpdateProduct()
        {
            if (SelectedProduct == null) return;
            if (!decimal.TryParse(ProductPrice, out decimal price)) return;

            SelectedProduct.Name = ProductName.Trim();
            SelectedProduct.Price = price;

            _context.Entry(SelectedProduct).State = EntityState.Modified;
            _context.SaveChanges();

            RefreshProductList();
            SelectedProduct = null;
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;

            _context.Products.Remove(SelectedProduct);
            _context.SaveChanges();

            Products.Remove(SelectedProduct);
            SelectedProduct = null;
        }

        private void ClearFields()
        {
            ProductName = string.Empty;
            ProductPrice = string.Empty;
        }

        private void RefreshProductList()
        {
            var updatedProducts = _context.Products.OrderBy(p => p.Id).ToList();
            Products.Clear();
            foreach (var product in updatedProducts)
                Products.Add(product);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
