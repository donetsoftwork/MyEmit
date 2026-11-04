using Hand.Creational;
using System.Linq.Expressions;

namespace PocoEmit.Builders;

/// <summary>
/// 表达式构造器
/// </summary>
public interface IExpressionCreator : ICreator<Expression>
{
    /// <summary>
    /// 值类型
    /// </summary>
    Type ValueType { get; }
}
