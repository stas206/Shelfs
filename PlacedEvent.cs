using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class PlacedEvent : IJournalEntry
    {
        private char shelf;
        private int slot;
        private string itemName;

        public char Shelf
        {
            get {  return shelf; }
        }
        public int Slot
        {
            get { return  slot; }
        }
        public string ItemName
        {
            get { return itemName; }
        }

        public PlacedEvent(char shelf, int slot, string itemName)
        {
            this.shelf = shelf;
            this.slot = slot;
            this.itemName = itemName;
        }

        public string ToLogLine()
        {
            return $"{Shelf}|{Slot}|{ItemName}";
        }

        public string ToScreenLine()
        {
            return $"Размещение | полка {Shelf} | слот {Slot} | товар «{ItemName}»";
        }

        public static PlacedEvent FromLogLine(string line)
        {
            var parts = line.Split('|');
            return new PlacedEvent(
                char.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2]
                );
        }
    }
}
