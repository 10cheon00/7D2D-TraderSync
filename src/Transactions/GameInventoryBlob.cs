using System.IO;

namespace TraderSync.Transactions
{
    // Preserve grid dimensions, locks, preferences and the selected toolbelt slot.
    internal static class GameInventoryBlob
    {
        internal static ItemStackGrid Read(MemoryStream blob, bool backpack)
        {
            ItemStackGrid grid = null;
            StreamUtils.FromBlob(blob, reader =>
            {
                byte version = reader.ReadByte();
                if (version != (backpack ? 2 : 1))
                    throw new InvalidDataException("Unsupported inventory format.");
                grid = ItemStackGrid.Read(reader, StreamModeRead.Persistency);
            });
            if (grid == null) throw new InvalidDataException("Missing inventory data.");
            return grid;
        }

        internal static MemoryStream Replace(MemoryStream blob, bool backpack, ItemStack[] slots)
        {
            var grid = Read(blob, backpack);
            byte selected = 0;
            if (!backpack)
                StreamUtils.FromBlob(blob, reader =>
                {
                    reader.ReadByte();
                    ItemStackGrid.Read(reader, StreamModeRead.Persistency);
                    selected = reader.ReadByte();
                });
            if (grid.Length != slots.Length)
                throw new InvalidDataException("Inventory size changed during trade.");
            grid.SetItems(slots, false);
            return StreamUtils.ToBlob(writer =>
            {
                ((BinaryWriter)writer).Write((byte)(backpack ? 2 : 1));
                grid.Write(writer, StreamModeWrite.Persistency);
                if (!backpack) ((BinaryWriter)writer).Write(selected);
            });
        }
    }
}

