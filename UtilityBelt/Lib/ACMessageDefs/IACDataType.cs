using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ACMessageDefs.DataTypes {
    public interface IACDataType {
        /// <summary>
        /// Populates this data type instance from a BinaryReader buffer
        /// </summary>
        /// <param name="buffer">BinaryReader instance to read from</param>
        void ReadFromBuffer(BinaryReader buffer);
    }

    public interface IACMessageType : IACDataType {

    }
}
