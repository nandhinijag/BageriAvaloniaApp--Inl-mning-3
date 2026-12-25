using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Core.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;
using System.Linq;
using Client.DTOs;
using Core.Specification;
using Client.Extensions;
using Infrastructure.Specification;

namespace Client.ViewModels;

public partial class RawMaterialsViewModel : ViewModelBase
{
    private readonly IGenericRepository<RawMaterial>? _repo;
    private readonly IGenericRepository<Supplier>? _supprepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    [ObservableProperty]
    public partial string? EditItemNr { get; set; }
    [ObservableProperty]
    public partial string? EditItemName { get; set; }

    [ObservableProperty]
    public partial decimal EditPrice { get; set; }
    [ObservableProperty]
    public partial Supplier? EditedSupplier { get; set; }
    [ObservableProperty]
    public partial string? EditSupplierName { get; set; }

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<RawMaterialListDto> RawMaterials { get; set; } = [];
    [ObservableProperty]
    public partial ObservableCollection<Supplier> Suppliers { get; set; } = [];
    private int _editrawMaterialId;

    public RawMaterialsViewModel()
    {
        PageTitle = "Råvaror";
    }

    public RawMaterialsViewModel(IGenericRepository<RawMaterial> repo, IGenericRepository<Supplier> supprepo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
        _supprepo = supprepo;
        PageTitle = "Råvaror";
        Init();
    }
    private async void Init()
    {
        await LoadRawMaterials();
        Suppliers = [with(await _supprepo!.ListAllAsync())];
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadRawMaterials();
    }



    [RelayCommand]
    private async Task Edit(int id)
    {
        ShowDialog = true;
        var rawMaterial = await _repo!.FindByIdAsync(id);
        if (rawMaterial is not null)
        {
            _editrawMaterialId = id;
            EditItemNr = rawMaterial.ItemNumber;
            EditItemName = rawMaterial.ItemName;
            EditPrice = rawMaterial.PricePerKg;
            EditedSupplier = Suppliers.FirstOrDefault(
             s => s.Id == rawMaterial.SupplierId);
            
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
    }
    // [RelayCommand]
    // private async Task SaveEdit()
    // {
    //     try
    //     {
    //         if (_repo is not null)
    //         {
    //             var rawMaterial = await _repo!.FindByIdAsync(_editrawMaterialId);
    //             if (rawMaterial is null)
    //             {
    //                 Console.WriteLine("Raw material not found!");
    //                 return;
    //             }


    //             rawMaterial.PricePerKg = EditPrice;
    //             rawMaterial.SupplierId = EditedSupplier?.Id;
    //              _repo.Update(rawMaterial);

    //             if (await _repo.SaveAllAsync())
    //             {
    //                 Console.WriteLine("Råvara uppdaterad!");
    //                 ShowDialog = false;
    //                 await LoadRawMaterials();
    //             }
    //             else
    //             {
    //                 Console.WriteLine("No changes saved!");
    //             }

    //         }
    //     }

    //     catch (Exception ex)
    //     {
    //         Console.WriteLine(ex.Message);
    //     }

    // }



    private async Task LoadRawMaterials()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new RawMaterialSpecification(SearchValue, null));
                RawMaterials = new ObservableCollection<RawMaterialListDto>([.. entities.Select(p => p.MapTo())]);//(entities.Select(p=>p.MapTo()).ToList());

            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }
}





