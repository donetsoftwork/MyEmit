using Hand.Creational;
using System.Linq.Expressions;

namespace PocoEmit.Builders;

/// <summary>
/// 表达式构造器
/// </summary>
/// <param name="valueType"></param>
/// <param name="original"></param>
public class ExpressionCreator(Type valueType, ICreator<Expression> original)
    : IExpressionCreator
{
    #region 配置
    private readonly Type _valueType = valueType;
    private readonly ICreator<Expression> _original = original;
    /// <summary>
    /// 值类型
    /// </summary>
    public Type ValueType
        => _valueType;
    /// <summary>
    /// 原始表达式构造器
    /// </summary>
    public ICreator<Expression> Original
        => _original;
    #endregion

    /// <inheritdoc />
    public Expression Create()
        => _original.Create();
}
