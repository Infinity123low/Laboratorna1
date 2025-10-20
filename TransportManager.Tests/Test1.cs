using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using TransportManager;

namespace TransportManager.Tests
{
    [TestClass]
    public class VehicleTests
    {
        [TestMethod]
        public void ElectricScooter_ShouldHaveCorrectTypeAndName()
        {
            var scooter = new ElectricScooter("Xiaomi M365");
            Assert.AreEqual("Xiaomi M365", scooter.Name);
            Assert.AreEqual("ElectricScooter", scooter.TypeName);
        }

        [TestMethod]
        public void Car_ShouldHaveCorrectTypeAndName()
        {
            var car = new Car("Tesla Model 3");
            Assert.AreEqual("Tesla Model 3", car.Name);
            Assert.AreEqual("Car", car.TypeName);
        }

        [TestMethod]
        public void VehicleManager_AddVehicle_ShouldIncreaseCount()
        {
            var manager = new VehicleManager();
            var car = new Car("Toyota Camry");

            manager.AddVehicle(car);

            Assert.AreEqual(1, manager.Vehicles.Count);
            Assert.AreEqual("Toyota Camry", manager.Vehicles[0].Name);
        }

        [TestMethod]
        public void VehicleManager_RemoveVehicleAt_ShouldRemoveCorrectly()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("Audi A6"));
            manager.AddVehicle(new ElectricScooter("Segway Ninebot"));

            bool removed = manager.RemoveVehicleAt(0);

            Assert.IsTrue(removed);
            Assert.AreEqual(1, manager.Vehicles.Count);
            Assert.AreEqual("Segway Ninebot", manager.Vehicles[0].Name);
        }

        [TestMethod]
        public void VehicleManager_RemoveVehicleAt_InvalidIndex_ShouldReturnFalse()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("BMW i8"));

            bool result = manager.RemoveVehicleAt(5); // несуществующий индекс

            Assert.IsFalse(result);
            Assert.AreEqual(1, manager.Vehicles.Count);
        }

        [TestMethod]
        public void VehicleManager_SaveAndLoad_ShouldRestoreData()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("Tesla Model 3"));
            manager.AddVehicle(new ElectricScooter("Xiaomi M365"));

            string path = Path.GetTempFileName();
            manager.SaveToFile(path);

            // Загружаем в новый менеджер
            var manager2 = new VehicleManager();
            manager2.LoadFromFile(path);

            Assert.AreEqual(2, manager2.Vehicles.Count);
            Assert.AreEqual("Tesla Model 3", manager2.Vehicles[0].Name);
            Assert.AreEqual("Car", manager2.Vehicles[0].TypeName);
            Assert.AreEqual("ElectricScooter", manager2.Vehicles[1].TypeName);

            File.Delete(path);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void VehicleManager_LoadFromFile_ShouldThrowIfFileMissing()
        {
            var manager = new VehicleManager();
            manager.LoadFromFile("non_existing_file.txt");
        }
    }
}
