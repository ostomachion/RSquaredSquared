using System;
using System.Linq.Expressions;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;

namespace RSquaredSquared.Benchmarks;
[CPUUsageDiagnoser]
public class Matrix4DTransformBenchmark
{
    private object _matrix = null!;
    private object _vector = null!;
    private Func<object, object, object> _transform = null!;
    [GlobalSetup]
    public void Setup()
    {
        Assembly assembly = typeof(Form1).Assembly;
        Type matrixType = assembly.GetType("RSquaredSquared.Matrix4D", throwOnError: true)!;
        Type vectorType = assembly.GetType("RSquaredSquared.Vector4D", throwOnError: true)!;
        MethodInfo createPlaneRotation = matrixType.GetMethod("CreatePlaneRotation", BindingFlags.Public | BindingFlags.Static)!;
        MethodInfo transformMethod = matrixType.GetMethod("Transform", BindingFlags.Public | BindingFlags.Instance)!;
        ConstructorInfo vectorConstructor = vectorType.GetConstructor(new[] { typeof(double), typeof(double), typeof(double), typeof(double) })!;
        _matrix = createPlaneRotation.Invoke(null, new object[] { 0, 3, Math.PI / 6D })!;
        _vector = vectorConstructor.Invoke(new object[] { 0.35D, -0.75D, 0.5D, 0.9D });
        _transform = CreateTransformDelegate(matrixType, vectorType, transformMethod);
    }

    [Benchmark]
    public object Transform() => _transform(_matrix, _vector);
    private static Func<object, object, object> CreateTransformDelegate(Type matrixType, Type vectorType, MethodInfo transformMethod)
    {
        ParameterExpression matrixParameter = Expression.Parameter(typeof(object), "matrix");
        ParameterExpression vectorParameter = Expression.Parameter(typeof(object), "vector");
        UnaryExpression matrixCast = Expression.Convert(matrixParameter, matrixType);
        UnaryExpression vectorCast = Expression.Convert(vectorParameter, vectorType);
        MethodCallExpression call = Expression.Call(matrixCast, transformMethod, vectorCast);
        UnaryExpression boxedResult = Expression.Convert(call, typeof(object));
        return Expression.Lambda<Func<object, object, object>>(boxedResult, matrixParameter, vectorParameter).Compile();
    }
}