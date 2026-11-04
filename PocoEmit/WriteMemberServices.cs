using Hand.Reflection;
using PocoEmit.Builders;
using PocoEmit.Collections;
using PocoEmit.Converters;
using PocoEmit.Members;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit;

/// <summary>
/// 成员写入扩展方法
/// </summary>
public static partial class PocoEmitServices
{
    #region GetWriteAction
    /// <summary>
    /// 写成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="memberName"></param>
    /// <returns></returns>
    public static Action<TInstance, TValue>? GetWriteAction<TInstance, TValue>(this IPoco poco, string memberName)
    {
        var writer = poco.GetEmitWriter<TInstance>(memberName);
        if (writer is null)
            return null;
        return GetWriteAction<TInstance, TValue>(poco, writer);
    }
    /// <summary>
    /// 写成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static Action<TInstance, TValue>? GetWriteAction<TInstance, TValue>(this IPoco poco, MemberInfo member)
    {
        var emitWriter = MemberContainer.Instance.MemberWriterCacher.Get(member);
        if (emitWriter is null)
            return null;
        return GetWriteAction<TInstance, TValue>(poco, emitWriter);
    }
    /// <summary>
    /// 写成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="emitWriter"></param>
    /// <returns></returns>
    public static Action<TInstance, TValue> GetWriteAction<TInstance, TValue>(this IPoco poco, IEmitMemberWriter emitWriter)
    {
        var instanceType = typeof(TInstance);
        var valueType = typeof(TValue);
        var checkInstance = CheckInstanceType(poco, ref emitWriter, instanceType);
        var checkValue = CheckValueType(poco, ref emitWriter, valueType);
        if (checkInstance && checkValue)
        {
            if (emitWriter.Compiled && emitWriter is ICompiledWriter<TInstance, TValue> typeWriter)
                return typeWriter.WriteAction;
            var writeAction = CompileAction<TInstance, TValue>(emitWriter);
            MemberContainer.Instance.MemberWriterCacher.Save(emitWriter.Info, new CompiledWriter<TInstance, TValue>(emitWriter, writeAction));
            return writeAction;
        }
        return CompileAction<TInstance, TValue>(emitWriter);
    }
    #endregion
    #region GetMemberWriter
    /// <summary>
    /// 获取成员写入器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="memberName"></param>
    /// <returns></returns>
    public static IMemberWriter<TInstance, TValue>? GetMemberWriter<TInstance, TValue>(this IPoco poco, string memberName)
    {
        var writer = poco.GetEmitWriter<TInstance>(memberName);
        if (writer is null)
            return null;
        return GetMemberWriter<TInstance, TValue>(poco, writer);
    }
    /// <summary>
    /// 获取成员写入器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static IMemberWriter<TInstance, TValue>? GetMemberWriter<TInstance, TValue>(this IPoco poco, MemberInfo member)
    {
        var emitWriter = MemberContainer.Instance.MemberWriterCacher.Get(member);
        if (emitWriter is null)
            return null;
        return GetMemberWriter<TInstance, TValue>(poco, emitWriter);
    }
    /// <summary>
    /// 获取成员写入器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="emitWriter"></param>
    /// <returns></returns>
    public static IMemberWriter<TInstance, TValue> GetMemberWriter<TInstance, TValue>(this IPoco poco, IEmitMemberWriter emitWriter)
    {
        var instanceType = typeof(TInstance);
        var valueType = typeof(TValue);
        var checkInstance = CheckInstanceType(poco, ref emitWriter, instanceType);
        var checkValue = CheckValueType(poco, ref emitWriter, valueType);
        if (checkInstance && checkValue)
        {
            if (emitWriter.Compiled && emitWriter is ICompiledWriter<TInstance, TValue> compiledWriter)
                return compiledWriter;
            compiledWriter = new CompiledWriter<TInstance, TValue>(emitWriter, CompileAction<TInstance, TValue>(emitWriter));
            MemberContainer.Instance.MemberWriterCacher.Save(emitWriter.Info, compiledWriter);
            return compiledWriter;
        }
        return new CompiledWriter<TInstance, TValue>(emitWriter, CompileAction<TInstance, TValue>(emitWriter));
    }
    #endregion
    #region Check
    ///// <summary>
    ///// 检查类型
    ///// </summary>
    ///// <param name="poco"></param>
    ///// <param name="emitWriter"></param>
    ///// <param name="instanceType"></param>
    ///// <param name="valueType"></param>
    ///// <param name="noConvert"></param>
    ///// <returns></returns>
    //public static bool CheckType(this IPoco poco, ref IEmitMemberWriter emitWriter, Type instanceType, Type valueType, out bool noConvert)
    //{
    //    if (CheckInstanceType(poco, ref emitWriter, instanceType, out noConvert)
    //        && CheckValueType(poco, ref emitWriter, valueType, out var noConvert2))
    //    {
    //        if (!noConvert2)
    //            noConvert = false;
    //        return true;
    //    }
    //    return false;
    //}
    /// <summary>
    /// 处理实例类型转化
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="emitWriter"></param>
    /// <param name="instanceType"></param>
    /// <returns></returns>
    public static bool CheckInstanceType(this IPoco poco, ref IEmitMemberWriter emitWriter, Type instanceType)
    {
        var instanceType0 = emitWriter.InstanceType;
        if (instanceType == instanceType0)
            return true;
        var emitConverter = poco.GetEmitConverter(instanceType, instanceType0) ?? new EmitConverter(false, new(instanceType, instanceType0));
        emitWriter = new ConvertInstanceWriter(emitConverter, emitWriter);
        return false;
    }
    /// <summary>
    /// 处理值类型转化
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="emitWriter"></param>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public static bool CheckValueType(this IPoco poco, ref IEmitMemberWriter emitWriter, Type valueType)
    {
        var valueType0 = emitWriter.ValueType;
        if (valueType == valueType0)
            return true;
        var emitConverter = poco.GetEmitConverter(valueType, valueType0) ?? new EmitConverter(false, new(valueType, valueType0));
        emitWriter = new ConvertValueWriter(emitConverter, emitWriter);
        return false;
    }
    #endregion
    #region Build
    /// <summary>
    /// 写入委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="emit"></param>
    /// <returns></returns>
    public static Expression<Action<TInstance, TValue>> Build<TInstance, TValue>(this IEmitMemberWriter emit)
    {
        var instance = Expression.Parameter(typeof(TInstance), "instance");
        var value = Expression.Parameter(typeof(TValue), "value");
        return Expression.Lambda<Action<TInstance, TValue>>(emit.Write(instance, value), instance, value);
    }
    #endregion
    #region Compile
    /// <summary>
    /// 编译成员写入器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="writer"></param>
    /// <returns></returns>
    public static Action<TInstance, TValue> CompileAction<TInstance, TValue>(this IEmitMemberWriter writer)
        => Compiler._instance.CompileDelegate(writer.Build<TInstance, TValue>());
    #endregion
}
