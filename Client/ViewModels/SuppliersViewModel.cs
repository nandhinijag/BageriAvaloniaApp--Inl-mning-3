using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
   private readonly IGenericRepository<Supplier>? _repo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private int _supplierId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public SuppliersViewModel()
    {
        PageTitle = "Råvaror";
    }

    public SuppliersViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
        PageTitle = "Leverantörer";
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadSupplier();
    }
    private async void Init()
    {
        await LoadSupplier();
    }

    private async Task LoadSupplier()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new SupplierSpecification(SearchValue));
               // Suppliers = new ObservableCollection<SupplierListDto>([.. entities.Select(p=>p.MapTo())]);//(entities.Select(p=>p.MapTo()).ToList());
                 Suppliers = [with(entities.Select((s,index) =>
                 {
                     var val = s.MapTo();
                     val.RowNumber = index + 1;
                     return val;
                 }))];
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
    private async Task Delete(int id)
    {
        try
        {
            _supplierId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }
     [RelayCommand]
    private async Task Edit(int id)
    {
        var supplier = await _repo!.FindByIdAsync(id);
        if (supplier is not null)
        {
            Console.WriteLine(supplier.SupplierName);
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
    }



    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        var supplier = await _repo!.FindByIdAsync(_supplierId);
        if (supplier is not null)
        {
            _repo.Delete(supplier);
               if (await _repo.SaveAllAsync())
                {
                    Console.WriteLine("Saved");
                     await LoadSupplier();
                }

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
