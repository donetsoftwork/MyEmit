using Hand.Creational;
using PocoEmit.Configuration;
using System.Linq.Expressions;

namespace PocoEmit.Builders;

/// <summary>
/// 委托构建器
/// </summary>
/// <param name="func"></param>
public class FuncBuilder<TValue>(Expression<Func<TValue>> func)
    : IExpressionCreator
    , IEmitExecuter
{
    #region 配置
    private readonly Type _valueType = typeof(TValue);
    private readonly Expression<Func<TValue>> _func = func;
    /// <summary>
    /// 委托表达式
    /// </summary>
    public Expression<Func<TValue>> Func
        => _func;
    /// <summary>
    /// 值类型
    /// </summary>
    public Type ValueType
        => _valueType;
    #endregion
    /// <inheritdoc />
    public Expression<Func<TValue>> Create()
        => _func;
    /// <inheritdoc />
    Expression ICreator<Expression>.Create()
        => _func.Body;

    /// <inheritdoc />
    Expression IEmitExecuter.Execute(IEmitBuilder builder)
        => _func.Body;
}
