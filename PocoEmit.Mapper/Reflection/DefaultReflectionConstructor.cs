using System.Reflection;

namespace PocoEmit.Reflection;

/// <summary>
/// 默认反射构造函数
/// </summary>
public class DefaultReflectionMethod(bool parameterCountDesc)
    : IReflectionMethod
{
    #region 配置
    private readonly bool _parameterCountDesc = parameterCountDesc;
    /// <summary>
    /// 获取参数最多的还是最少的
    /// </summary>
    public bool ParameterCountDesc 
        => _parameterCountDesc;
    #endregion
    /// <inheritdoc />
    public virtual ConstructorInfo? GetConstructor(Type instanceType)
    {
        return Sort(instanceType.GetConstructors())
            .FirstOrDefault();
    }
    /// <inheritdoc />
    public virtual MethodInfo? GetStaticMethod(Type declareType, Type sourceType, Type destType)
    {
        return Sort(GetStaticMethods(declareType, sourceType, destType))
            .FirstOrDefault();
    }
    /// <inheritdoc />
    public virtual MethodInfo? GetInstanceMethod(Type instanceType, Type destType)
    {
        return Sort(GetInstanceMethods(instanceType, destType))
            .FirstOrDefault();
    }
    /// <summary>
    /// 排序
    /// </summary>
    /// <param name="list"></param>
    /// <returns></returns>
    protected virtual IEnumerable<TMethod> Sort<TMethod>(IEnumerable<TMethod> list)
        where TMethod : MethodBase
    {
        if (_parameterCountDesc)
            return list.OrderByDescending(c => c.GetParameters().Length);
        return list.OrderBy(c => c.GetParameters().Length);
    }
    /// <summary>
    /// 获取转化类型静态方法
    /// </summary>
    /// <param name="declareType"></param>
    /// <param name="sourceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    public static IEnumerable<MethodInfo> GetStaticMethods(Type declareType, Type sourceType, Type destType)
        => declareType.GetMethods()
            .Where(method => CheckStaticConvertMethod(method, sourceType, destType));
    /// <summary>
    /// 获取转化类型实例方法
    /// </summary>
    /// <param name="instanceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    public static IEnumerable<MethodInfo> GetInstanceMethods(Type instanceType, Type destType)
        => instanceType.GetMethods()
            .Where(c => !c.IsStatic && c.ReturnType == destType);
    /// <summary>
    /// 判断是否为类型转化静态方法
    /// </summary>
    /// <param name="method"></param>
    /// <param name="sourceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    public static bool CheckStaticConvertMethod(MethodInfo method, Type sourceType, Type destType)
    {
        if (method.IsStatic && method.ReturnType == destType)
        {
            var parameters = method.GetParameters();
            return parameters.Length >= 1 && parameters[0].ParameterType.IsAssignableFrom(sourceType);
        }
        return false;
    }
}
