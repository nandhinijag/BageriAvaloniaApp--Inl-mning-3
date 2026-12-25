using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class EditRawMaterialViewModel : ViewModelBase
{
    private readonly IGenericRepository<RawMaterial>? _repo;
    private readonly IGenericRepository<Supplier>? _supprepo;
    [ObservableProperty]
    public partial string? EditItemNr { get; set; } 
    [ObservableProperty]
    public partial string? EditItemName { get; set; }

    [ObservableProperty]
    public partial decimal EditPrice { get; set; }
    [ObservableProperty]
    public partial int? SupplierId { get; set; }
    [ObservableProperty]
    public partial ObservableCollection<Supplier> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }
    [ObservableProperty]
    public partial Supplier? EditedSupplier { get; set; }
    private int _editrawMaterialId;
    private int _editlId;

    public EditRawMaterialViewModel()
    {
        PageTitle = "Redigera råvara";

    }
    public EditRawMaterialViewModel(IGenericRepository<RawMaterial> repo, IGenericRepository<Supplier> supprepo)
    {
        _repo = repo;
        _supprepo = supprepo;
        PageTitle = "Redigera råvara";
    }
    public async void Init(int id)
    {
        _editlId = id;
        Suppliers = [with(await _supprepo!.ListAllAsync())];
        await LoadEditRawMaterial();
       
    }
    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_repo is not null)
            {
                var rawMaterial = await _repo!.FindByIdAsync(_editrawMaterialId);
                if (rawMaterial is null)
                {
                    Console.WriteLine("Hittade ingen råvara!!");
                    return;
                }


                rawMaterial.PricePerKg = EditPrice;
                rawMaterial.SupplierId = EditedSupplier?.Id;
                 _repo.Update(rawMaterial);

                if (await _repo.SaveAllAsync())
                {
                    Console.WriteLine("Råvara uppdaterad!");
                    ShowDialog = false;
                }
                else
                {
                    Console.WriteLine("Inga ändringar sparade!");
                }

            }
        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private void ClearData()
    {

        EditPrice = 0;
        EditedSupplier = null;
    }
    private async Task LoadEditRawMaterial()
    {
        ShowDialog = true;
        var rawMaterial = await _repo!.FindByIdAsync(_editlId);
        if (rawMaterial is not null)
        {
            _editrawMaterialId = _editlId;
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

}
