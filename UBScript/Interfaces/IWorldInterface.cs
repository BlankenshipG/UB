using System.Collections.Generic;

namespace UBScript.Interfaces {
    public interface IWorldInterface {
        IEnumerable<IWeenie> Weenies { get; }

        IWeenie GetWeenie(uint id);
        bool WeenieExists(uint id);
    }
}