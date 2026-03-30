using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class MovedEvent : IJournalEntry
    {
        private char sourceShelf;
        private int sourceSlot;

        private char destShelf;
        private int destSlot;

        private string itemName;

        public char SourceShelf
        {
            get { return sourceShelf; }
        }
        public int SourceSlot
        {
            get { return sourceSlot; }
        }
        public char DestShelf
        {
            get { return destShelf; }
        }
        public int DestSlot
        {
            get { return destSlot; }
        }
        public string ItemName
        {
            get { return itemName; }
        }

        public MovedEvent(char sourceShelf, int sourceSlot, char destShelf, int destSlot, string itemName)
        {
            this.sourceShelf = sourceShelf;
            this.sourceSlot = sourceSlot;
            this.destShelf = destShelf;
            this.destSlot = destSlot;
            this.itemName = itemName;
        }

        public string ToLogLine()
        {
            return $"{SourceShelf}|{SourceSlot}|{DestShelf}|{DestSlot}|{ItemName}";
        }

        public string ToScreenLine()
        {
            return $"Перенос | с {SourceShelf}:{SourceSlot} на {DestShelf}:{DestSlot} | товар «{ItemName}»";
        }

        public static MovedEvent FromLogLine(string line)
        {
            var parts = line.Split('|');
            return new MovedEvent(
                char.Parse(parts[0]),
                int.Parse(parts[1]),
                char.Parse(parts[2]),
                int.Parse(parts[3]),
                parts[4]
                );
        }
    }
}
