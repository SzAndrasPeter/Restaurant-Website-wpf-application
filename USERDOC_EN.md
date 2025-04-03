# 3. Mici kifőzdéje®


## INTRODUCTION
The application is an interactive restaurant system that allows users
to reserve a table, place orders, manage receipts, and exit the program.
The application starts with a main menu from which the individual functions are accessible.


## MAIN MENU
The main menu is the application's home screen, which contains the following elements:

- **Restaurant Logo**: A circular logo showing the *restaurant chef*.
- **Title**: The name of the restaurant.
- **Main buttons**:
    - **Booking**: Open the table reservation menu.
    - **Order**: Order food.
    - **Billing**: Issue the invoice and pay.
    - **Exit**: Close the application.

Users can navigate between the individual menu items with the mouse.


## TABLE RESERVATION
The reservation system allows users to reserve tables in advance at the restaurant. The process is as follows:

1. **Provide contact information**: To confirm the reservation, the user provides their email address and phone number.
2. **Select date and time**: The user uses a calendar and time selector to specify the reservation time (e.g. "2025.04.10. 18:00").
> ! The restaurant only accepts reservations maximum 30 days in advance!
3. **Number of guests**: The number of people the reservation is for.
4. **Save**: The system checks whether there is already a reservation for the given time with the same email address or phone number.
5. **Confirm**: If the reservation is successful, a message is displayed and the system saves the data in a JSON file.


Cancel reservations is located on the right side of the screen.
Here, users can cancel their reservations by entering their email address.


## ORDERING
The restaurant application also includes an ordering system that allows you to select traditional Hungarian dishes and then place your order.
The ordering process:
1. **Display**: The restaurant's current offer is displayed in the form of a menu design.
2. **Select dishes**: The user can select the desired products, the order quantity of which can be adjusted with a slider.
> ! Help for the menu can be found on the *Help* tab in the upper right corner!
3. **Set quantity**: You can set the desired quantity to order by adjusting the slider (0 - 8).
4. **Place order**: After the summary, the system saves the order and sends a confirmation.


## BILLING
Users can view and pay their invoices here:
1. **Identify**: The user enters the email address used for booking and ordering, so they receive the corresponding invoice.
2. **View Invoice**: All invoices associated with the email can be viewed at once, with prices and totals.
3. **Payment**: The receipt is paid by clicking the *OK* button.
4. **Payment Confirmation**: After a successful transaction, the invoice is closed.


## EXIT
Users can close the application using the *Kilépés* button.


### SUMMARY
This application offers a complete restaurant management system that makes it easy for customers to book tables, order and pay.
The simple interface and interactive features ensure a user-friendly experience.

If you have any questions, please contact our staff on our *website*!

Image sources:
- https://www.magyaros-etterem.hu/heti-menue
- https://diningcity.hu/magyaros-etterem-budapest

Enjoy your meal and have fun:
MENŐ BOHÓCOK - 2025.04.03.