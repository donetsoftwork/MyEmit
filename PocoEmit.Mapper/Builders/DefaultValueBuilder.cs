using Hand.Reflection;
using PocoEmit.Configuration;
using PocoEmit.Members;
using System.Linq.Expressions;

namespace PocoEmit.Builders;

/// <summary>
/// 复杂类型默认值构造器
/// </summary>
/// <param name="provider"></param>
public class DefaultValueBuilder(DefaultValueProvider provider)
    : EmitBuilder
{
    #region 配置
    /// <summary>
    /// 映射配置
    /// </summary>
    private readonly IMapperOptions _options = provider.Options;
    /// <summary>
    /// 默认值构造器
    /// </summary>
    private readonly DefaultValueProvider _provider = provider;
    /// <summary>
    /// 默认值变量
    /// </summary>
    private readonly Dictionary<Type, ParameterExpression> _defaultValues = [];
    #endregion
    #region Check
    /// <summary>
    /// 类型默认值
    /// </summary>
    /// <param name="entityType"></param>
    /// <returns></returns>
    public virtual IExpressionCreator? Check(Type entityType)
    {
        if (_options.TryGetConfig(entityType, out var config))
            return config;
        var isAbstract = entityType.IsAbstract || entityType.IsInterface;
        if (isAbstract)
            return null;
        var expr = Build(entityType);
        if (expr is null)
            return null;
        Add(expr);
        return new ExpressionCreator(entityType, this);
    }
    #endregion
    /// <summary>
    /// 构建对象表达式
    /// </summary>
    /// <returns></returns>
    public Expression? Build(Type entityType)
    {
        if (_options.TryGetConfig(entityType, out var memberBuilder))
            return this.Execute(memberBuilder);
        // 基元、数组、集合类型不处理
        if (_options.CheckPrimitive(entityType) || entityType.IsArray || ReflectionType.HasGenericType(entityType, typeof(IEnumerable<>)))
            return null;
        var newExpr = New(entityType);
        if (newExpr is null)
            return null;
        var members = _options.MemberCacher.Get(entityType).EmitWriters.Values;
        if (members.Count == 0)
            return newExpr;
        var entity = CreateTemp(entityType);
        if (entity is null)
            return null;
        this.Assign(entity, newExpr);
        _provider.CheckMembers(this, entity, members);
        return entity;
    }
    /// <summary>
    /// Emit新对象表达式
    /// </summary>
    /// <returns></returns>
    private NewExpression? New(Type entityType)
    {
        var constructor = _options.GetConstructor(entityType);
        if (constructor is not null)
        {
            var parameters = constructor.GetParameters();
            if (parameters.Length == 0)
                return Expression.New(constructor);
            var args = CreateParameters(ConstructorParameterMember.Convert(constructor, parameters));
            if (args is null)
                return null;
            return Expression.New(constructor, args);
        }
        if (entityType.IsValueType)
            return Expression.New(entityType);
        return null;
    }
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="parameters"></param>
    /// <returns></returns>
    private Expression[]? CreateParameters(ConstructorParameterMember[] parameters)
    {
        var arguments = new Expression[parameters.Length];
        var index = 0;
        foreach (var parameter in parameters)
        {
            var parameterType = parameter.ValueType;
            if (_options.TryGetConfig(parameterType, out var builder))
            {
                arguments[index++] = this.Execute(builder);
            }
            else
            {
                var expression = parameter.DefaultValue ?? Build(parameterType);
                if (expression is null)
                    return null;
                arguments[index++] = expression;
            }
        }
        return arguments;
    }
    /// <summary>
    /// 循环引用检测(默认值专用)
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private new ParameterExpression? CreateTemp(Type type)
    {
        // 循环引用检测
        // todo: 按类型排重太简单粗暴,会导致误伤(比如同类型的两个属性)
        if (_defaultValues.ContainsKey(type))
            return null;
        var defaultValue = this.Declare(type, "v");
        _defaultValues.Add(type, defaultValue);
        return defaultValue;
    }
}
