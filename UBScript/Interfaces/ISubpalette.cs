namespace UBScript.Interfaces {
    public interface ISubpalette {
        uint Palette { get; }
        byte Offset { get; }
        byte NumColors { get; }
    }
}