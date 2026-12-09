namespace CMaps.Data.Excepcions;

public class ProhibitException : CMapsException
{
    public ProhibitException(string missatge) : base(missatge) { }
}