using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Restaurant_Lib;
using RestaurantWPF;

namespace RestaurantTests
{
    public class Tests
    {
        private MainWindow _mainWindow;
        private FoglalasWindow _foglalasWindow;
        private RendelesWindow _rendelesWindow;
        private SzamlazasWindow _szamlazasWindow;

        [SetUp]
        public void Setup()
        {
            _mainWindow = new MainWindow();
            _foglalasWindow = new FoglalasWindow();
            _rendelesWindow = new RendelesWindow();
            _szamlazasWindow = new SzamlazasWindow();
        }

        [Test]
        public void Fomenu_BetoltodikHelyesen()
        {
            Assert.IsNotNull(_mainWindow);
            Assert.IsNotNull(_mainWindow.Logo);
            Assert.IsNotNull(_mainWindow.FoglalasButton);
            Assert.IsNotNull(_mainWindow.RendelesButton);
            Assert.IsNotNull(_mainWindow.SzamlaButton);
            Assert.IsNotNull(_mainWindow.KilepesButton);
        }

        [Test]
        public void Foglalas_HozzaadasaSikeres()
        {
            _foglalasWindow.ReservationDatePicker.SelectedDate = DateTime.Today.AddDays(1);
            _foglalasWindow.TimeComboBox.SelectedItem = "18:00";
            _foglalasWindow.EmailCim.Text = "test@example.com";
            _foglalasWindow.Telefonszam.Text = "123456789";
            _foglalasWindow.PeopleComboBox.SelectedItem = "2";

            bool siker = _foglalasWindow.MentesFoglalas();
            Assert.IsTrue(siker, "A foglalás mentése nem sikerült.");
        }

        [Test]
        public void Foglalas_DuplikacioEllenorzese()
        {
            _foglalasWindow.ReservationDatePicker.SelectedDate = DateTime.Today.AddDays(1);
            _foglalasWindow.TimeComboBox.SelectedItem = "18:00";
            _foglalasWindow.EmailCim.Text = "test@example.com";
            _foglalasWindow.Telefonszam.Text = "123456789";
            _foglalasWindow.PeopleComboBox.SelectedItem = "2";

            _foglalasWindow.MentesFoglalas();
            bool masodikFoglalas = _foglalasWindow.MentesFoglalas();
            Assert.IsFalse(masodikFoglalas, "A duplikált foglalás nem lett észlelve.");
        }

        [Test]
        public void Rendeles_HozzaadasaSikeres()
        {
            _rendelesWindow.AddOrder("Pizza", 2);
            _rendelesWindow.AddOrder("Pasta", 1);

            List<Order> orders = _rendelesWindow.GetOrders();
            Assert.AreEqual(2, orders.Count, "A rendelések száma nem egyezik.");
        }

        [Test]
        public void Rendeles_TorleseSikeres()
        {
            _rendelesWindow.AddOrder("Pizza", 2);
            _rendelesWindow.RemoveOrder("Pizza");

            List<Order> orders = _rendelesWindow.GetOrders();
            Assert.AreEqual(0, orders.Count, "A rendelés törlése nem sikerült.");
        }

        [Test]
        public void Kilepes_GombMegnyomasa_BezarjaAzAblakot()
        {
            bool result = _mainWindow.Kilepes();
            Assert.IsTrue(result, "A kilépés gomb nem működik megfelelően.");
        }
    }
}
