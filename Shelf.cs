using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class Shelf
    {
        private string[] slots;
        public char name;

        public char Name
        {
            get { return name; }
        }

        public Shelf(char name, int slotCount)
        {
            this.name = name;
            slots = new string[slotCount];
        }
        public int SlotCount
        {
            get { return slots.Length; }
        }

        public bool Place(int slot, string itemName)
        {
            if (slot < 1 || slot > slots.Length)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(slots[slot - 1]))
            {
                return false;
            }

            slots[slot - 1] = itemName;

            return true;
        }

        public bool Take(int slot, out string itemName)
        {
            itemName = null;
            if (slot < 1 || slot > slots.Length)
            {
                return false;
            }

            if (string.IsNullOrEmpty(slots[slot - 1]))
            {
                return false;
            }

            itemName = slots[slot - 1];
            slots[slot - 1] = null;

            return true;
        }

        public string Peek(int slot)
        {
            if (slot < 1 || slot > slots.Length)
            {
                return null;
            }

            return slots[slot - 1];
        }
    }
}
