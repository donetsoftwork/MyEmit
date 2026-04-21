using Hand.Reflection;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Converters;

/// <summary>
/// 参数复制器
/// </summary>
public class CloneConverter(Type clonedType)
    : IEmitConverter
{
    #region 配置
    private readonly Type _clonedType = clonedType;
    private readonly PairTypeKey _key = new(clonedType, clonedType);
    /// <summary>
    /// 被复制类型
    /// </summary>
    public Type ClonedType
        => _clonedType;
    /// <inheritdoc />
    public PairTypeKey Key
        => _key;
    /// <inheritdoc />
    bool ICompileInfo.Compiled
        => false;
    #endregion
    /// <inheritdoc />
    public Expression Convert(Expression expression)
        // cloned.Clone() as TCloned;
        => EmitHelper.CheckType(Expression.Call(EmitHelper.CheckType(expression, typeof(ICloneable)), _cloneMethod), _clonedType);
    #region 反射
    /// <summary>
    /// Clone方法
    /// </summary>
    private static readonly MethodInfo _cloneMethod = EmitHelper.GetActionMethodInfo((ICloneable cloneable) => cloneable.Clone());
    #endregion
    /// <summary>
    /// 获取复制器
    /// </summary>
    /// <param name="clonedType"></param>
    /// <returns></returns>
    public static IEmitConverter GetCloner(Type clonedType)
    {
        var cloneMethod = clonedType.GetMethod("Clone", []);
        if (cloneMethod is not null)
            return new TypedCloneConverter(clonedType, cloneMethod);
        if (PairTypeKey.CheckValueType(clonedType, typeof(ICloneable)))
            return new CloneConverter(clonedType);
        return null;
    }
    /// <summary>
    /// 获取复制器
    /// </summary>
    /// <typeparam name="TCloned"></typeparam>
    /// <returns></returns>
    public static IEmitConverter GetCloner<TCloned>()
        => GetCloner(typeof(TCloned));
}
