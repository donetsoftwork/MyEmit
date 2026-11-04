using System;
using System.Reflection;

namespace PocoEmit.Reflection;

/// <summary>
/// 反射方法
/// </summary>
public interface IReflectionMethod
{
    /// <summary>
    /// 获取构造函数
    /// </summary>
    /// <param name="instanceType"></param>
    /// <returns></returns>
    ConstructorInfo? GetConstructor(Type instanceType);
    /// <summary>
    /// 获取转化类型静态方法
    /// </summary>
    /// <param name="declareType"></param>
    /// <param name="sourceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    MethodInfo? GetStaticMethod(Type declareType, Type sourceType, Type destType);
    /// <summary>
    /// 获取转化类型实例方法
    /// </summary>
    /// <param name="instanceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    MethodInfo? GetInstanceMethod(Type instanceType, Type destType);
}
