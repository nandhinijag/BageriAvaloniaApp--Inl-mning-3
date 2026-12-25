using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;
using Infrastructure.Data.Migrations;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supprepo;
    private readonly IGenericRepository<PostalCode>? _porepo;

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string? Phone { get; set; }
    [ObservableProperty]
    public partial string? AddressLine { get; set; }
    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;
    [ObservableProperty]
    public partial ObservableCollection<PostalCode> PostalCodes { get; set; } = [];
    [ObservableProperty]
    public partial PostalCode? SelectedPostalCode { get; set; }
    public AddSupplierViewModel()
    {
        PageTitle = "Ny Leverantör";
    }
    public AddSupplierViewModel(IGenericRepository<Supplier> supprepo, IGenericRepository<PostalCode> porepo)
    {
        _supprepo = supprepo;
        _porepo = porepo;
        PageTitle = "Ny Leverantör";
        Init();

    }

    private async void Init()
    {
            PostalCodes = [with(await _porepo!.ListAsync(new PostalCodeSpecification()))];
    }


    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_supprepo is not null && SelectedPostalCode is not null)
            {
                Supplier supplier = new()
                {
                    SupplierName = SupplierName,
                    ContactPerson = ContactPerson,
                    Email = Email,
                    Phone = Phone
                };
                Address address = new()

                {
                    AddressLine = AddressLine!,
                    PostalCodeId = SelectedPostalCode!.Id

                };
                SupplierAddress supplierAddress = new()
                {
                    Supplier = supplier,
                    Address = address
                };
                supplier.Addresses.Add(supplierAddress);
                _supprepo.Add(supplier);
                if (await _supprepo.SaveAllAsync())
                {
                    Console.WriteLine("New Supplier Saved");
                }

                ClearData();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    partial void OnSelectedPostalCodeChanged(PostalCode? value)
    {
        City = value?.City?.Name ?? string.Empty;
    }
    private void ClearData()
    {
        SupplierName = string.Empty;
        ContactPerson = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        AddressLine = string.Empty;
        SelectedPostalCode = null;
        City = string.Empty;

    }



}
