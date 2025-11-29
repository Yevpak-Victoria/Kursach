using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json; 
using WarehouseApp.Models;

namespace WarehouseApp.Data
{
    public static class Database
    {
        private static readonly string filePath = "equipment.json";
        private static List<Equipment> equipmentList = new List<Equipment>();

        static Database()
        {
            Load();
        }

        public static List<Equipment> GetAll()
        {
            return equipmentList;
        }

        public static void Add(Equipment eq)
        {
            eq.Id = Guid.NewGuid();
            equipmentList.Add(eq);
            Save();
        }

        public static void Update(Equipment updated)
        {
            var index = equipmentList.FindIndex(e => e.Id == updated.Id);
            if (index != -1)
            {
                equipmentList[index] = updated;
                Save();
            }
        }

        public static void Delete(Guid id)
        {
            var item = equipmentList.FirstOrDefault(e => e.Id == id);
            if (item != null)
            {
                equipmentList.Remove(item);
                Save();
            }
        }

        private static void Load()
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var items = JsonConvert.DeserializeObject<List<Equipment>>(json);
                if (items != null && items.Count > 0)
                {
                    equipmentList = items;
                    return;
                }
            }

            // Якщо база відсутня або порожня — заповнюємо тестовими даними
            equipmentList = GetDefaultEquipment();
            Save();
        }

        private static List<Equipment> GetDefaultEquipment()
        {
            var now = DateTime.Now;

            return new List<Equipment>
    {
        new Equipment { Id = Guid.NewGuid(), Name = "Маршрутизатор TP-Link", Type = "Мережеве обладнання", Quantity = 10, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Кабель Ethernet 20м", Type = "Кабелі", Quantity = 150, Status = "В наявності", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Комутатор D-Link", Type = "Мережеве обладнання", Quantity = 5, Status = "Замовлено", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Антена Ubiquiti", Type = "Антени", Quantity = 3, Status = "Списано", Warehouse = "Склад 3", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Оптичний кабель", Type = "Кабелі", Quantity = 80, Status = "В наявності", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Патч-панель 24 порти", Type = "Аксесуари", Quantity = 12, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Медіаконвертер", Type = "Мережеве обладнання", Quantity = 7, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Wi-Fi точка доступу", Type = "Мережеве обладнання", Quantity = 9, Status = "Закінчилося", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Кронштейн для антени", Type = "Аксесуари", Quantity = 25, Status = "В наявності", Warehouse = "Склад 3", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Патч-корд 1м", Type = "Кабелі", Quantity = 100, Status = "В наявності", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Блок живлення 12V", Type = "Електроніка", Quantity = 15, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Шафа 19\" 6U", Type = "Аксесуари", Quantity = 4, Status = "Замовлено", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Інжектор PoE", Type = "Мережеве обладнання", Quantity = 20, Status = "В наявності", Warehouse = "Склад 3", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Сервер міні", Type = "Серверне обладнання", Quantity = 2, Status = "Списано", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Оптичний спліттер", Type = "Оптичне обладнання", Quantity = 18, Status = "В наявності", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Гофротруба 16мм", Type = "Аксесуари", Quantity = 60, Status = "В наявності", Warehouse = "Склад 2", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Кабель живлення", Type = "Кабелі", Quantity = 200, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Маркер для кабелю", Type = "Аксесуари", Quantity = 30, Status = "Закінчилося", Warehouse = "Склад 3", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Модем ADSL", Type = "Мережеве обладнання", Quantity = 8, Status = "Замовлено", Warehouse = "Склад 3", CreatedAt = now, UpdatedAt = now },
        new Equipment { Id = Guid.NewGuid(), Name = "Шкаф монтажний", Type = "Аксесуари", Quantity = 1, Status = "В наявності", Warehouse = "Склад 1", CreatedAt = now, UpdatedAt = now }
    };
        }

        private static void Save()
        {
            var json = JsonConvert.SerializeObject(equipmentList, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
