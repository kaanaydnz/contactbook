
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CetContact.Data;
using CetContact.Models;
using ContactPhone = CetContact.Models.ContactPhone;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
        LoadContacts();
    }

    public ObservableCollection<PhoneContact> Contacts { get; } = [];
    public ObservableCollection<PhoneContact> FilteredContacts { get; } = [];
    public ObservableCollection<ContactPhone> PhoneNumbers { get; } = [];

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Phone { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";
    private string _searchText = "";

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                SearchContacts();
            }
        }
    }
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        Name = value?.Name ?? "";
        Phone = "";
        Email = value?.Email ?? "";

        PhoneNumbers.Clear();

        if (value != null)
        {
            var phones = _database.GetPhones(value.Id);

            foreach (var phone in phones)
                PhoneNumbers.Add(phone);

            if (PhoneNumbers.Count == 0 &&
                !string.IsNullOrWhiteSpace(value.PhoneNumber))
            {
                PhoneNumbers.Add(new ContactPhone
                {
                    ContactId = value.Id,
                    PhoneNumber = value.PhoneNumber
                });
            }
        }
    }

    private void SearchContacts()
    {
        FilteredContacts.Clear();

        string search = SearchText.Trim();

        IEnumerable<PhoneContact> results;

        if (string.IsNullOrWhiteSpace(search))
        {
            results = Contacts;
        }
        else
        {
            results = Contacts.Where(contact =>
                (contact.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (contact.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (contact.PhoneNumber?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
            );
        }

        foreach (var contact in results)
        {
            FilteredContacts.Add(contact);
        }
    }

    private void LoadContacts()
    {
        Contacts.Clear();

        foreach (var contact in _database.GetAll())
        {
            var phones = _database.GetPhones(contact.Id);

            contact.PhoneNumber = string.Join(
                ", ",
                phones.Select(p => p.PhoneNumber)
            );

            Contacts.Add(contact);
        }

        SearchContacts();
    }

    [RelayCommand]
    private async Task AddPhone()
    {
        if (string.IsNullOrWhiteSpace(Phone))
        {
            await Shell.Current.DisplayAlert(
                "Warning",
                "Please enter a phone number.",
                "OK");
            return;
        }

        if (!Phone.All(c => c >= '0' && c <= '9'))
        {
            await Shell.Current.DisplayAlert(
                "Invalid Phone Number",
                "Phone number must contain numeric characters only.",
                "OK");
            return;
        }

        if (Phone.Length > 30)
        {
            await Shell.Current.DisplayAlert(
                "Invalid Phone Number",
                "Phone number cannot exceed 30 characters.",
                "OK");
            return;
        }

        PhoneNumbers.Add(new ContactPhone
        {
            ContactId = SelectedContact?.Id ?? 0,
            PhoneNumber = Phone
        });

        Phone = "";
    }

    [RelayCommand]
    private void RemovePhone(ContactPhone phone)
    {
        if (phone == null)
            return;

        PhoneNumbers.Remove(phone);
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert(
                "Warning",
                "Name is required.",
                "OK");
            return;
        }

        if (!string.IsNullOrWhiteSpace(Email))
        {
            string emailPattern = @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$";

            if (!Regex.IsMatch(Email.Trim(), emailPattern))
            {
                await Shell.Current.DisplayAlert(
                    "Invalid Email",
                    "Please enter a valid email address.",
                    "OK");
                return;
            }
        }

        if (!string.IsNullOrWhiteSpace(Phone))
        {
            if (!Phone.All(c => c >= '0' && c <= '9'))
            {
                await Shell.Current.DisplayAlert(
                    "Invalid Phone Number",
                    "Phone number must contain numeric characters only.",
                    "OK");
                return;
            }

            if (Phone.Length > 30)
            {
                await Shell.Current.DisplayAlert(
                    "Invalid Phone Number",
                    "Phone number cannot exceed 30 characters.",
                    "OK");
                return;
            }

            PhoneNumbers.Add(new ContactPhone
            {
                PhoneNumber = Phone
            });

            Phone = "";
        }

        var contact = new PhoneContact
        {
            Id = SelectedContact?.Id ?? 0,
            Name = Name,
            PhoneNumber = PhoneNumbers.FirstOrDefault()?.PhoneNumber,
            Email = Email
        };

        if (SelectedContact == null)
        {
            _database.AddContact(contact);
        }
        else
        {
            _database.Update(contact);
            _database.DeletePhonesForContact(contact.Id);
        }

        foreach (var phone in PhoneNumbers)
        {
            _database.AddPhone(new ContactPhone
            {
                ContactId = contact.Id,
                PhoneNumber = phone.PhoneNumber
            });
        }

        LoadContacts();
        Clear();
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedContact == null)
            return;

        _database.Delete(SelectedContact.Id);
        LoadContacts();
        Clear();
    }

    [RelayCommand]
    private void Clear()
    {
        SelectedContact = null;
        Name = "";
        Phone = "";
        Email = "";
        PhoneNumbers.Clear();
    }
}
