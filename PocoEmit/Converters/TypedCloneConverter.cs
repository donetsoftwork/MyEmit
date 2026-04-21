using Hand.Reflection;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Converters;

/// <summary>
/// 强类型参数复制器
/// </summary>
/// <param name="clonedType"></param>
/// <param name="cloneMethod"></param>
public class TypedCloneConverter(Type clonedType, MethodInfo cloneMethod)
    : IEmitConverter
{
    #region 配置
    private readonly MethodInfo _cloneMethod = cloneMethod;
    private readonly Type _clonedType = clonedType;
    private readonly PairTypeKey _key = new(clonedType, clonedType);
    /// <summary>
    /// 复制方法
    /// </summary>
    public MethodInfo CloneMethod
        => _cloneMethod;
    /// <inheritdoc />
    public PairTypeKey Key
        => _key;
    /// <inheritdoc />
    bool ICompileInfo.Compiled
        => false;
    #endregion
    /// <inheritdoc />
    public Expression Convert(Expression expression)
        // cloned.Clone();
        => EmitHelper.CheckType(Expression.Call(expression, _cloneMethod), _clonedType);
}
