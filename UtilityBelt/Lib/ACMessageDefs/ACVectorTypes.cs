using ACMessageDefs.DataTypes;
using ACMessageDefs.Lib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ACMessageDefs.DataTypes {
    /// <summary>
    /// List which is packable for network
    /// </summary>
    public class PackableList<T> {
        /// <summary>
        /// Number of items in the list
        /// </summary>
        public int count;

        /// <summary>
        /// Holds the actual item data
        /// </summary>
        public List<T> items { get; set; } = new List<T>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            count = BinaryHelpers.ReadInt32(buffer);
            for (var i = 0; i < count; i++) {
                items.Add(BinaryHelpers.ReadItem<T>(buffer));
            }
        }
    }

    /// <summary>
    /// HashTable which is packable for network
    /// </summary>
    public class PackableHashTable<T, U> : IACDataType {
        /// <summary>
        /// number of items in the table
        /// </summary>
        public short count;

        /// <summary>
        /// max size of the table
        /// </summary>
        public short tableSize;

        /// <summary>
        /// Holds the actual table data
        /// </summary>
        public Dictionary<T, U> table = new Dictionary<T, U>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            count = BinaryHelpers.ReadInt16(buffer);
            tableSize = BinaryHelpers.ReadInt16(buffer);
            for (var i = 0; i < count; i++) {
                T key = BinaryHelpers.ReadItem<T>(buffer);
                U value = BinaryHelpers.ReadItem<U>(buffer);
                table.Add(key, value);
            }
        }
    }

    /// <summary>
    /// List which is packable for network
    /// </summary>
    public class PList<T> : IACDataType {
        /// <summary>
        /// Number of items in the list
        /// </summary>
        public uint count;

        /// <summary>
        /// Holds the actual list data
        /// </summary>
        public List<T> items { get; set; } = new List<T>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < count; i++) {
                items.Add(BinaryHelpers.ReadItem<T>(buffer));
            }
        }
    }

    /// <summary>
    /// HashTable which is packable for network
    /// </summary>
    public class PHashTable<T, U> : IACDataType {
        /// <summary>
        /// packedSize
        /// </summary>
        public uint packedSize;

        /// <summary>
        /// Derived from packedSize. 
        /// </summary>
        public uint buckets { get => (uint)1 << ((int)packedSize >> 24); }

        /// <summary>
        /// Derived from packedSize. 
        /// </summary>
        public uint count { get => (packedSize & 0xFFFFFF); }

        /// <summary>
        /// Holds the actual table data
        /// </summary>
        public Dictionary<T, U> table { get; set; } = new Dictionary<T, U>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            packedSize = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < count; i++) {
                T key = BinaryHelpers.ReadItem<T>(buffer);
                U value = BinaryHelpers.ReadItem<U>(buffer);

                table.Add(key, value);
            }
        }
    }

    /// <summary>
    /// List which is packable for network
    /// </summary>
    public class PSmartArray<T> : IACDataType {
        /// <summary>
        /// Number of items in the list
        /// </summary>
        public uint count;

        /// <summary>
        /// Holds the actual array data
        /// </summary>
        public List<T> items { get; set; } = new List<T>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < count; i++) {
                items.Add(BinaryHelpers.ReadItem<T>(buffer));
            }
        }
    }
}
