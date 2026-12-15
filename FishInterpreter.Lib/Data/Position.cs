namespace FishInterpreter.Lib.Data;

public struct Position
{
    private int _xPos;
    private int _yPos;

    public int XPosition
    {
        get { return _xPos; }
        set { _xPos = value; }
    }
    public int YPosition
    {
        get { return _yPos; }
        set { _yPos = value; }
    }

    public Position()
    {
        _xPos = 0;
        _yPos = 0;
    }

    public Position(int xDir, int yDir)
    {
        _xPos = xDir;
        _yPos = yDir;
    }

    public override string ToString()
    {
        return $"({this.XPosition};{this.YPosition})";
    }

    public static bool operator ==(Position a, Position b) =>
      (a.XPosition == b.XPosition && a.YPosition == b.YPosition);

    public static Position operator %(Position a, Position b) =>
       new Position(a.XPosition % b.XPosition, a.YPosition % b.YPosition);

    public static bool operator !=(Position a, Position b) =>
        (a.XPosition != b.XPosition || a.YPosition != b.YPosition);

    public override bool Equals(object? o)
    {
        if (o == null || !(o is Position))
            return false;

        var pos = (Position)o;
        return (this.XPosition == pos.XPosition && this.YPosition == pos.YPosition);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

}
