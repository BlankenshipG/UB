namespace UBScript.Interfaces {
    public interface IFrame {
        IVector3 Origin { get; }
        IQuaternion Orientation { get; }
    }
}