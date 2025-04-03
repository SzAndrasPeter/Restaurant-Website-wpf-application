# TECHNICAL DOCUMENTATION


## SYSTEM ARCHITECTURE

The application is a *WPF (Windows Presentation Foundation)* based desktop application that follows the *MVVM (Model-View-ViewModel)* architecture.

- **View**: The graphical user interface (XAML files).
- **Model**: The data handled by the application, such as reservations and orders.
- **ViewModel**: The business logic that mediates between the View and the Model.


## TECHNOLOGIES

- **Language**: C#
- **Libraries used**: Newtonsoft.Json (for JSON file management)
- **Data management**: Data stored in JSON file


## MAIN FUNCTIONS

1. **Reservation management**
- Create and save reservation in JSON file
- Cancel reservation based on email address
- Check for duplicate reservations

2. **Order management**
- List dishes
- Quantity management
- Save orders

3. **Billing**
- Generate and display invoices
- Merge multiple invoices


## DATA MANAGEMENT

Data is stored in JSON files. Example of a reservation:

```
{
    "Email": "pelda@domain.com",
    "Telefon": "123456789",
    "Datum": "2024-04-10",
    "Idopont": "18:30",
    "Letszam": 4
}
```


## ERROR HANDLING

- In case of incorrect or incomplete data, the user receives a warning message.
- In case of incorrect JSON file format, the application automatically creates a new file.

***

This developer documentation provides a comprehensive overview of the internal workings of the application and further development options.

Image sources:
- https://www.magyaros-etterem.hu/heti-menue
- https://diningcity.hu/magyaros-etterem-budapest

MENŐ BOHÓCOK - 2025.04.03.