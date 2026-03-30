using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class FailedAttemptEvent : IJournalEntry
    {
        private char? shelf;
        private int? slot;
        private string operationType;
        private string reason;

        public char? Shelf
        {
            get { return shelf; }
        }
        public int? Slot
        {
            get { return slot; }
        }
        public string OperationType
        {
            get { return operationType; }
        }
        public string Reason
        {
            get { return reason; }
        }


        public FailedAttemptEvent(string operationType, char shelf, int slot, string reason)
        {
            this.shelf = shelf;
            this.slot = slot;
            this.operationType = operationType;
            this.reason = reason;
        }

        public FailedAttemptEvent(string operationType, string reason)
        {
            this.operationType = operationType;
            this.shelf = null;
            this.slot = null;
            this.reason = reason;
        }

        public FailedAttemptEvent(string operationType, char sourceShelf, int sourceSlot, char destShelf, int destSlot, string reason)
        {
            this.operationType = operationType;
            this.shelf = null;
            this.slot = null;
            this.reason = reason;
        }

        public string ToLogLine()
        {
            if (operationType == "Перенести")
            {
                return $"Failed|{operationType}|{reason}";
            }
            else
            {
                return $"Failed|{operationType}|{shelf}|{slot}|{reason}";
            }
        }

        public string ToScreenLine()
        {
            if (operationType == "Перенести")
            {
                return $"Неудача | {operationType} | причина: {reason}";
            }
            else
            {
                string shelfSlotInfo;
                if (Shelf.HasValue && Slot.HasValue)
                {
                    shelfSlotInfo = $"полка {Shelf} слот {Slot}";
                }
                else
                {
                    shelfSlotInfo = "неизвестно";
                }
                return $"Неудача | {operationType} | {shelfSlotInfo} | причина: {reason}";
            }

        }

        public static FailedAttemptEvent FromLogLine(string line)
        {
            var parts = line.Split('|');
            string operationType = parts[1];

            if (operationType == "Перенести")
            {
                string reason = parts[2];
                return new FailedAttemptEvent(operationType, reason);
            }
            else
            {
                char shelf = char.Parse(parts[2]);
                int slot = int.Parse(parts[3]);
                string reason = parts[4];
                return new FailedAttemptEvent(operationType, shelf, slot, reason);
            }
        }
    }
}
