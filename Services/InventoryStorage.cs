using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public class InventoryStorage
    {
        private readonly string _filePath;
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();
        private List<InventoryItem> _items = new List<InventoryItem>();
        private int _nextId = 1;

        public InventoryStorage()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Inventarizaciya");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "inventory.json");
            Load();
        }

        public IReadOnlyList<InventoryItem> GetAll()
        {
            return _items.AsReadOnly();
        }

        public void Add(InventoryItem item)
        {
            item.Id = _nextId++;
            _items.Add(item);
            Save();
        }

        public void Update(InventoryItem item)
        {
            int index = _items.FindIndex(i => i.Id == item.Id);
            if (index >= 0)
            {
                _items[index] = item;
                Save();
            }
        }

        public void Delete(int id)
        {
            _items.RemoveAll(i => i.Id == id);
            Save();
        }

        public InventoryItem GetById(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        private void Load()
        {
            if (!File.Exists(_filePath))
            {
                _items = new List<InventoryItem>();
                _nextId = 1;
                return;
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                _items = _serializer.Deserialize<List<InventoryItem>>(json) ?? new List<InventoryItem>();
                _nextId = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
            }
            catch
            {
                _items = new List<InventoryItem>();
                _nextId = 1;
            }
        }

        private void Save()
        {
            string json = _serializer.Serialize(_items);
            File.WriteAllText(_filePath, json);
        }
    }
}
