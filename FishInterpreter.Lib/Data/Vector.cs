namespace FishInterpreter.Lib.Data;

public class Vector
{
    private int _xDir;
    private int _yDir;

    public int XDirection
    {
        get { return _xDir; }
        set { _xDir = value; }
    }

    public int YDirection
    {
        get { return _yDir; }
        set { _yDir = value; }
    }

    public Vector(int xDir, int yDir)
    {
        _xDir = xDir;
        _yDir = yDir;
    }

    /// <summary>
    /// Swaps the X and Y directions.
    /// </summary>
    public Vector SwapXandYDirections()
    {
        return new Vector(YDirection, XDirection);
    }

    public Vector MultiplyDimensions(Vector other)
    {
        return new Vector(this.XDirection * other.XDirection,
                   this.YDirection * other.YDirection);
    }
    
    public override string ToString()
    {
        return $"[{this.XDirection} {this.YDirection}]";
    }

    public static Vector operator +(Vector a) => a;

    public static Vector operator +(Vector a, Vector b) =>
        new Vector(a.XDirection + b.XDirection,
                   a.YDirection + b.YDirection);

    public static Vector operator *(Vector a, int num) =>
        new Vector(a.XDirection * num, 
                   a.YDirection * num);

    public static Vector operator *(Vector a, Vector b) =>
        new Vector(a.XDirection * b.XDirection,
                   a.YDirection * b.YDirection);

    public static Position operator *(Position pos, Vector v) =>
        new Position(pos.XPosition * v.XDirection, 
                     pos.YPosition * v.YDirection);

    public static Position operator +(Position pos, Vector v) =>
        new Position(pos.XPosition + v.XDirection,
                     pos.YPosition + v.YDirection);
}