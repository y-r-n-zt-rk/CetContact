using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net.Mail;

using CetContact.Data;
using CetContact.Models;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
        LoadContacts();
    }
    
    // ObservableCollection tells the list on screen when items are added/removed.
    public ObservableCollection<PhoneContact> Contacts { get; } = [];
    public ObservableCollection<PhoneContact> FilteredContacts { get; } = [];
    public ObservableCollection<string> PhoneNumbers { get; } = [];
    
    // [ObservableProperty] generates the property-changed code for us.
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Phone { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";
    
    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

    // Runs automatically when SelectedContact changes: copy its values into the form.
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        try
        {
            Name = value?.Name ?? "";
            Email = value?.Email ?? "";

            PhoneNumbers.Clear();

            if (value != null)
            {
                foreach (var number in value.PhoneNumbers)
                    PhoneNumbers.Add(number);
            }

            Phone = "";
        }
        catch (Exception ex)
        {
            _ = ShowAlert("Error", $"Could not select contact: {ex.Message}");
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        FilterContacts();
    }

    private void LoadContacts()
    {
        try
        {
            Contacts.Clear();

            foreach (var contact in _database.GetAll())
                Contacts.Add(contact);

            FilterContacts();
        }
        catch (Exception ex)
        {
            _ = ShowAlert("Database Error",
                $"Could not load contacts: {ex.Message}");
        }
    }

    private void FilterContacts()
    {
        try
        {
            FilteredContacts.Clear();

            string search = SearchText.Trim();

            foreach (var contact in Contacts)
            {
                if (string.IsNullOrWhiteSpace(search) ||
                    contact.Name.Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    contact.Email.Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    contact.PhoneNumbers.Any(p =>
                        p.Contains(search, StringComparison.OrdinalIgnoreCase)))
                {
                    FilteredContacts.Add(contact);
                }
            }
        }
        catch (Exception ex)
        {
            _ = ShowAlert("Search Error",
                $"Could not search contacts: {ex.Message}");
        }
    }
    
    
    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);

            return address.Address == email &&
                   email.Contains('.') &&
                   !email.EndsWith('.');
        }
        catch
        {
            return false;
        }
    }
    
    private static async Task ShowAlert(string title, string message)
    {
        try
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (page != null)
                await page.DisplayAlert(title, message, "OK");
        }
        catch (Exception) {}
    }
    
    
    // [RelayCommand] generates a "SaveCommand" property that buttons can bind to.
    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await ShowAlert("Warning", "Name is required.");
                return;
            }

            if (PhoneNumbers.Count == 0)
            {
                await ShowAlert("Warning",
                    "Add at least one phone number.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(Email) &&
                !IsValidEmail(Email.Trim()))
            {
                await ShowAlert("Invalid Email",
                    "Enter a valid email address.");
                return;
            }

            var contact = new PhoneContact
            {
                Id = SelectedContact?.Id ?? 0,
                Name = Name.Trim(),
                Email = Email.Trim(),
                PhoneNumbers = PhoneNumbers.ToList()
            };

            if (SelectedContact == null)
                _database.AddContact(contact);
            else
                _database.Update(contact);

            LoadContacts();
            Clear();

            await ShowAlert("Success", "Contact saved successfully.");
        }
        catch (Exception ex)
        {
            await ShowAlert("Save Error",
                $"Could not save contact: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        try
        {
            if (SelectedContact == null)
            {
                await ShowAlert("Warning", "Select a contact first.");
                return;
            }

            bool confirm = await Application.Current!
                .Windows[0].Page!
                .DisplayAlert("Delete Contact",
                    "Are you sure you want to delete this contact?",
                    "Yes", "No");

            if (!confirm)
                return;

            _database.Delete(SelectedContact.Id);

            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            await ShowAlert("Delete Error",
                $"Could not delete contact: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Clear()
    {
        try
        {
            SelectedContact = null;
            Name = "";
            Phone = "";
            Email = "";
            PhoneNumbers.Clear();
        }
        catch (Exception ex)
        {
            _ = ShowAlert("Error",
                $"Could not clear form: {ex.Message}");
        }
    }
    
    [RelayCommand]
    private async Task AddPhone()
    {
        try
        {
            string number = Phone.Trim();

            if (string.IsNullOrWhiteSpace(number))
            {
                await ShowAlert("Warning", "Enter a phone number first.");
                return;
            }

            if (!number.All(char.IsDigit))
            {
                await ShowAlert("Invalid Phone",
                    "Phone numbers must contain numbers only.");
                return;
            }

            if (PhoneNumbers.Contains(number))
            {
                await ShowAlert("Warning",
                    "This phone number already exists.");
                return;
            }

            PhoneNumbers.Add(number);
            Phone = "";
        }
        catch (Exception ex)
        {
            await ShowAlert("Error",
                $"Could not add phone number: {ex.Message}");
        }
    }
    
    [RelayCommand]
    private async Task RemovePhone(string number)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(number))
                PhoneNumbers.Remove(number);
        }
        catch (Exception ex)
        {
            await ShowAlert("Error",
                $"Could not remove phone number: {ex.Message}");
        }
    }

}