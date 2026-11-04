using PocoEmit.Builders;
using PocoEmit.Collections;
using PocoEmit.Converters;
using PocoEmit.Members;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit;

/// <summary>
/// 成员读取扩展方法
/// </summary>
public static partial class PocoEmitServices
{
    #region GetReadFunc
    /// <summary>
    /// 读成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="memberName"></param>
    /// <returns></returns>
    public static Func<TInstance, TValue>? GetReadFunc<TInstance, TValue>(this IPoco poco, string memberName)
    {
        var reader = poco.GetEmitReader<TInstance>(memberName);
        if (reader is null)
            return null;
        return GetReadFunc<TInstance, TValue>(poco, reader);
    }
    /// <summary>
    /// 读成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static Func<TInstance, TValue>? GetReadFunc<TInstance, TValue>(this IPoco poco, MemberInfo member)
    {
        var emitReader = MemberContainer.Instance.MemberReaderCacher.Get(member);
        if (emitReader is null)
            return null;
        return GetReadFunc<TInstance, TValue>(poco, emitReader);
    }
    /// <summary>
    /// 读成员委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="emitReader"></param>
    /// <returns></returns>
    public static Func<TInstance, TValue> GetReadFunc<TInstance, TValue>(this IPoco poco, IEmitMemberReader emitReader)
    {
        var instanceType = typeof(TInstance);
        var valueType = typeof(TValue);
        var checkInstance = CheckInstanceType(poco, ref emitReader, instanceType);
        var checkValue = CheckValueType(poco, ref emitReader, valueType);
        if(checkInstance && checkValue)
        {
            if (emitReader.Compiled && emitReader is ICompiledReader<TInstance, TValue> compiledReader)
                return compiledReader.ReadFunc;
            var readFunc = CompileFunc<TInstance, TValue>(emitReader);
            MemberContainer.Instance.MemberReaderCacher.Save(emitReader.Info, new CompiledReader<TInstance, TValue>(emitReader, readFunc));
            return readFunc;
        }
        return CompileFunc<TInstance, TValue>(emitReader);
    }
    #endregion
    #region GetMemberReader
    /// <summary>
    /// 获取成员读取器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="memberName"></param>
    /// <returns></returns>
    public static IMemberReader<TInstance, TValue>? GetMemberReader<TInstance, TValue>(this IPoco poco, string memberName)
    {
        var reader = poco.GetEmitReader<TInstance>(memberName);
        if (reader is null)
            return null;
        return GetMemberReader<TInstance, TValue>(poco, reader);
    }
    /// <summary>
    /// 获取成员读取器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static IMemberReader<TInstance, TValue>? GetMemberReader<TInstance, TValue>(this IPoco poco, MemberInfo member)
    {
        var emitReader = MemberContainer.Instance.MemberReaderCacher.Get(member);
        if (emitReader is null)
            return null;
        return GetMemberReader<TInstance, TValue>(poco, emitReader);
    }
    /// <summary>
    /// 获取成员读取器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="poco"></param>
    /// <param name="emitReader"></param>
    /// <returns></returns>
    public static IMemberReader<TInstance, TValue> GetMemberReader<TInstance, TValue>(this IPoco poco, IEmitMemberReader emitReader)
    {
        var instanceType = typeof(TInstance);
        var valueType = typeof(TValue);
        var checkInstance = CheckInstanceType(poco, ref emitReader, instanceType);
        var checkValue = CheckValueType(poco, ref emitReader, valueType);
        if (checkInstance && checkValue)
        {
            if (emitReader.Compiled && emitReader is ICompiledReader<TInstance, TValue> compiledReader)
                return compiledReader;
            compiledReader = new CompiledReader<TInstance, TValue>(emitReader, CompileFunc<TInstance, TValue>(emitReader));
            MemberContainer.Instance.MemberReaderCacher.Save(emitReader.Info, compiledReader);
            return compiledReader;

        }
        var instance = Expression.Parameter(instanceType, "instance");
        return new CompiledReader<TInstance, TValue>(emitReader, CompileFunc<TInstance, TValue>(emitReader));
    }
    #endregion
    #region CheckType
    /// <summary>
    /// 处理实例类型转化
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="emitReader"></param>
    /// <param name="instanceType"></param>
    /// <returns></returns>
    internal static bool CheckInstanceType(this IPoco poco, ref IEmitMemberReader emitReader, Type instanceType)
    {
        var instanceType0 = emitReader.InstanceType;
        if (instanceType == instanceType0)
            return true;
        var emitConverter = poco.GetEmitConverter(instanceType, instanceType0) ?? new EmitConverter(false, new(instanceType, instanceType0));
        emitReader = new ConvertInstanceReader(emitConverter , emitReader); ;
        return false;
    }
    /// <summary>
    /// 处理值类型转化
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="emitReader"></param>
    /// <param name="valueType"></param>
    /// <returns></returns>
    internal static bool CheckValueType(this IPoco poco, ref IEmitMemberReader emitReader, Type valueType)
    {
        var valueType0 = emitReader.ValueType;
        if (valueType == valueType0)
            return true;
        var emitConverter = poco.GetEmitConverter(valueType0, valueType) ?? new EmitConverter(false, new(valueType0, valueType));
        emitReader = new ConvertValueReader(emitReader, emitConverter, valueType);
        return false;
    }
    /// <summary>
    /// 验证值类型转化
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="emitReader"></param>
    /// <param name="valueType"></param>
    /// <returns></returns>
    internal static bool VerifyValueType(this IPoco poco, ref IEmitMemberReader emitReader, Type valueType)
    {
        var valueType0 = emitReader.ValueType;
        if (valueType == valueType0)
            return true;
        var emitConverter = poco.GetEmitConverter(valueType0, valueType);
        if (emitConverter is not null)
        {
            emitReader = new ConvertValueReader(emitReader, emitConverter, valueType);
            return true;
        }
        return false;
    }
    #endregion
    #region Build
    /// <summary>
    /// 转换委托
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="emit"></param>
    /// <returns></returns>
    public static Expression<Func<TInstance, TValue>> Build<TInstance, TValue>(this IEmitMemberReader emit)
    {
        var instance = Expression.Parameter(typeof(TInstance), "instance");
        return Expression.Lambda<Func<TInstance, TValue>>(emit.Read(instance), instance);
    }
    #endregion
    #region Compile
    /// <summary>
    /// 编译成员读取器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="reader"></param>
    /// <returns></returns>
    public static Func<TInstance, TValue> CompileFunc<TInstance, TValue>(this IEmitMemberReader reader)
        => Compiler._instance.CompileDelegate(reader.Build<TInstance, TValue>());
    #endregion
}
