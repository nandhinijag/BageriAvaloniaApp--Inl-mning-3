using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Microsoft.CodeAnalysis;

namespace Client.ViewModels;

public partial class AddRawMaterialViewModel : ViewModelBase
{

    private readonly IGenericRepository<RawMaterial>? _repo;
    private readonly IGenericRepository<Supplier>? _supprepo;
    [ObservableProperty]
    public partial string ItemNumber { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string ItemName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial int QuantityInStock { get; set; }
    [ObservableProperty]
    public partial decimal PricePerKg { get; set; }
    [ObservableProperty]
    public partial int? SupplierId { get; set; }
    [ObservableProperty]
    public partial ObservableCollection<Supplier> Suppliers { get; set; } = [];
    [ObservableProperty]
    public partial Supplier? SelectedSupplier { get; set; }


    // Endast för design och preview hantering
    /* Ta bort när allt fungerar!!! */
    // TODO: Ta bort när allt fungerar...
    public AddRawMaterialViewModel()
    {
        PageTitle = "Ny Råvara";
       
    }

    /*********************************************/

    public AddRawMaterialViewModel(IGenericRepository<RawMaterial> repo, IGenericRepository<Supplier> supprepo)
    {
        _repo = repo;
        _supprepo = supprepo;
        PageTitle = "Ny Råvara";
         Init();
    }
    private async void Init()
    {
        Suppliers = [with(await _supprepo!.ListAllAsync())];
    }


    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_repo is not null)
            {
                RawMaterial rm = new()
                {
                    ItemNumber = ItemNumber,
                    ItemName = ItemName,
                    QuantityInStock = QuantityInStock,
                    PricePerKg = PricePerKg,
                    SupplierId = SelectedSupplier?.Id

                };

                _repo.Add(rm);
                if (await _repo.SaveAllAsync())
                {
                    Console.WriteLine("Saved");
                }

                ClearData();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    private void ClearData()
    {
        ItemNumber = string.Empty;
        ItemName = string.Empty;
        QuantityInStock = 0;
        PricePerKg = 0;
        SelectedSupplier = null;
    }
}

