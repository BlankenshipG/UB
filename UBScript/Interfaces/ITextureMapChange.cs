namespace UBScript.Interfaces {
    public interface ITextureMapChange {
        byte PartIndex { get; }
        uint OldTexID { get; }
        uint NewTexID { get; }
    }
}