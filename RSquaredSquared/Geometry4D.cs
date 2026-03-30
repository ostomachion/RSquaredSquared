namespace RSquaredSquared;

internal readonly record struct Vector4D(double X, double Y, double Z, double W)
{
    public static Vector4D Zero { get; } = new(0D, 0D, 0D, 0D);

    public static Vector4D operator +(Vector4D left, Vector4D right)
        => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

    public static Vector4D operator -(Vector4D left, Vector4D right)
        => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
}

internal sealed class Matrix4D
{
    private readonly double[,] _elements;

    private Matrix4D(double[,] elements)
    {
        _elements = elements;
    }

    public static Matrix4D Identity { get; } = new(
        new double[,]
        {
            { 1D, 0D, 0D, 0D },
            { 0D, 1D, 0D, 0D },
            { 0D, 0D, 1D, 0D },
            { 0D, 0D, 0D, 1D },
        });

    public static Matrix4D CreatePlaneRotation(int axisA, int axisB, double angle)
    {
        double[,] elements =
        {
            { 1D, 0D, 0D, 0D },
            { 0D, 1D, 0D, 0D },
            { 0D, 0D, 1D, 0D },
            { 0D, 0D, 0D, 1D },
        };

        double sin = Math.Sin(angle);
        double cos = Math.Cos(angle);
        elements[axisA, axisA] = cos;
        elements[axisA, axisB] = -sin;
        elements[axisB, axisA] = sin;
        elements[axisB, axisB] = cos;
        return new Matrix4D(elements);
    }

    public Matrix4D Multiply(Matrix4D other)
    {
        ArgumentNullException.ThrowIfNull(other);

        double[,] result = new double[4, 4];

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                double value = 0D;

                for (int index = 0; index < 4; index++)
                {
                    value += _elements[row, index] * other._elements[index, column];
                }

                result[row, column] = value;
            }
        }

        return new Matrix4D(result);
    }

    public Matrix4D Transpose()
    {
        double[,] result = new double[4, 4];

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                result[row, column] = _elements[column, row];
            }
        }

        return new Matrix4D(result);
    }

    public Vector4D Transform(Vector4D vector)
    {
        double x = vector.X;
        double y = vector.Y;
        double z = vector.Z;
        double w = vector.W;

        return new Vector4D(
            (_elements[0, 0] * x) + (_elements[0, 1] * y) + (_elements[0, 2] * z) + (_elements[0, 3] * w),
            (_elements[1, 0] * x) + (_elements[1, 1] * y) + (_elements[1, 2] * z) + (_elements[1, 3] * w),
            (_elements[2, 0] * x) + (_elements[2, 1] * y) + (_elements[2, 2] * z) + (_elements[2, 3] * w),
            (_elements[3, 0] * x) + (_elements[3, 1] * y) + (_elements[3, 2] * z) + (_elements[3, 3] * w));
    }
}

internal readonly record struct EdgeDefinition(int StartVertexIndex, int EndVertexIndex);

internal sealed class ShapeTopology
{
    public ShapeTopology(IReadOnlyList<Vector4D> vertices, IReadOnlyList<EdgeDefinition> edges)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        ArgumentNullException.ThrowIfNull(edges);

        Vertices = vertices;
        Edges = edges;
    }

    public IReadOnlyList<Vector4D> Vertices { get; }

    public IReadOnlyList<EdgeDefinition> Edges { get; }
}

internal sealed class ShapeDefinition
{
    private readonly Func<Vector4D, bool> _contains;

    public ShapeDefinition(string displayName, Func<Vector4D, bool> contains, ShapeTopology? topology = null)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        ArgumentNullException.ThrowIfNull(contains);

        DisplayName = displayName;
        _contains = contains;
        Topology = topology;
    }

    public string DisplayName { get; }

    public ShapeTopology? Topology { get; }

    public bool Contains(Vector4D point) => _contains(point);

    public override string ToString() => DisplayName;
}

internal static class ShapeCatalog
{
    public static IReadOnlyList<ShapeDefinition> CreateDefaultShapes()
        =>
        [
            new(
                Strings.ShapeTesseractName,
                static point =>
                    Math.Abs(point.X) <= 1D &&
                    Math.Abs(point.Y) <= 1D &&
                    Math.Abs(point.Z) <= 1D &&
                    Math.Abs(point.W) <= 1D,
                CreateTesseractTopology()),
            new(
                Strings.ShapeCubinderName,
                static point =>
                    (point.X * point.X) + (point.Y * point.Y) <= 1D &&
                    Math.Abs(point.Z) <= 1D &&
                    Math.Abs(point.W) <= 1D),
            new(
                Strings.ShapeSpherinderName,
                static point =>
                    (point.X * point.X) +
                    (point.Y * point.Y) +
                    (point.Z * point.Z) <= 1D &&
                    Math.Abs(point.W) <= 1D),
            new(
                Strings.ShapeDuocylinderName,
                static point =>
                    (point.X * point.X) + (point.Y * point.Y) <= 1D &&
                    (point.Z * point.Z) + (point.W * point.W) <= 1D),
            new(
                Strings.ShapeHypersphereName,
                static point =>
                    (point.X * point.X) +
                    (point.Y * point.Y) +
                    (point.Z * point.Z) +
                    (point.W * point.W) <= 1D),
            new(
                Strings.ShapeSpheritorusName,
                static point =>
                {
                    double xyRadius = Math.Sqrt((point.X * point.X) + (point.Y * point.Y));
                    double tubeDistance = xyRadius - 0.95D;
                    return (tubeDistance * tubeDistance) +
                        (point.Z * point.Z) +
                        (point.W * point.W) <= 0.55D * 0.55D;
                }),
            new(
                Strings.ShapeTigerName,
                static point =>
                {
                    double xyRadius = Math.Sqrt((point.X * point.X) + (point.Y * point.Y));
                    double zwRadius = Math.Sqrt((point.Z * point.Z) + (point.W * point.W));
                    double xyOffset = xyRadius - 0.8D;
                    double zwOffset = zwRadius - 0.8D;
                    return (xyOffset * xyOffset) + (zwOffset * zwOffset) <= 0.34D * 0.34D;
                }),
            new(
                Strings.ShapeTorisphereName,
                static point =>
                {
                    double xyzRadius = Math.Sqrt((point.X * point.X) + (point.Y * point.Y) + (point.Z * point.Z));
                    double shellOffset = xyzRadius - 0.95D;
                    return (shellOffset * shellOffset) + (point.W * point.W) <= 0.45D * 0.45D;
                }),
            new(
                Strings.ShapeTorinderName,
                static point =>
                {
                    double xyRadius = Math.Sqrt((point.X * point.X) + (point.Y * point.Y));
                    double torusOffset = xyRadius - 0.95D;
                    return (torusOffset * torusOffset) + (point.Z * point.Z) <= 0.38D * 0.38D &&
                        Math.Abs(point.W) <= 0.55D;
                }),
            new(
                Strings.ShapeDitorusName,
                static point =>
                {
                    double xyRadius = Math.Sqrt((point.X * point.X) + (point.Y * point.Y));
                    double zwRadius = Math.Sqrt((point.Z * point.Z) + (point.W * point.W));
                    double xyOffset = xyRadius - 1.02D;
                    double zwOffset = zwRadius - 0.62D;
                    return (xyOffset * xyOffset) + (zwOffset * zwOffset) <= 0.28D * 0.28D;
                })
        ];

    private static ShapeTopology CreateTesseractTopology()
    {
        Vector4D[] vertices = new Vector4D[16];
        List<EdgeDefinition> edges = [];

        for (int mask = 0; mask < vertices.Length; mask++)
        {
            vertices[mask] = new(
                GetCoordinate(mask, 0),
                GetCoordinate(mask, 1),
                GetCoordinate(mask, 2),
                GetCoordinate(mask, 3));

            for (int axis = 0; axis < 4; axis++)
            {
                if ((mask & (1 << axis)) != 0)
                {
                    continue;
                }

                edges.Add(new EdgeDefinition(mask, mask | (1 << axis)));
            }
        }

        return new ShapeTopology(vertices, edges);
    }

    private static double GetCoordinate(int mask, int axis)
        => (mask & (1 << axis)) == 0 ? -1D : 1D;
}
