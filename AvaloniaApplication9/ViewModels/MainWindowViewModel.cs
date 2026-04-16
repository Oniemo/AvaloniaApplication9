namespace AvaloniaApplication9.ViewModels;

using Npgsql.EntityFrameworkCore.PostgreSQL;
using System.Collections.ObjectModel;
using AvaloniaApplication9.Data;
using Microsoft.EntityFrameworkCore.Design;
using System;


public class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Product> Product { get; } = new();

    public MainWindowViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        foreach (var product in db.Product)
        {
            Product.Add(product);
        }
    }
}
