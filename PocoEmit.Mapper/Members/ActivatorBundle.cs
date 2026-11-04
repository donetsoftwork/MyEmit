using PocoEmit.Activators;
using PocoEmit.Configuration;
using System.Reflection;

namespace PocoEmit.Members;

/// <summary>
/// 激活器信息
/// </summary>
/// <param name="options"></param>
/// <param name="instanceType"></param>
/// <param name="constructor"></param>
/// <param name="parameters"></param>
/// <param name="parameterDictionary"></param>
public class ActivatorBundle(IMapperOptions options, Type instanceType, ConstructorInfo constructor, ParameterInfo[] parameters, IDictionary<string, ParameterInfo> parameterDictionary/*, IDictionary<string, IEmitMemberWriter> writers*/)
    : MethodBundle<ConstructorInfo>(options, constructor, parameters, parameterDictionary)
{
    /// <summary>
    /// 激活器信息
    /// </summary>
    /// <param name="options"></param>
    /// <param name="instanceType"></param>
    /// <param name="constructor"></param>
    /// <param name="parameters"></param>
    public ActivatorBundle(IMapperOptions options, Type instanceType, ConstructorInfo constructor, ParameterInfo[] parameters)
        : this(options, instanceType, constructor, parameters, parameters.ToDictionary(p => p.Name!, StringComparer.OrdinalIgnoreCase)/*, new Dictionary<string, IEmitMemberWriter>(StringComparer.OrdinalIgnoreCase)*/)
    {
    }
    /// <summary>
    /// 激活器信息
    /// </summary>
    /// <param name="options"></param>
    /// <param name="instanceType"></param>
    /// <param name="constructor"></param>
    public ActivatorBundle(IMapperOptions options, Type instanceType, ConstructorInfo constructor)
        : this(options, instanceType, constructor, constructor.GetParameters())
    {
    }


    #region 配置
    private readonly Type _instanceType = instanceType;
    //private readonly IDictionary<string, IEmitMemberWriter> _writers = writers;
    /// <summary>
    /// 实体类型
    /// </summary>
    public Type InstanceType
        => _instanceType;
    ///// <summary>
    ///// 成员写入器
    ///// </summary>
    //public IEnumerable<IEmitMemberWriter> Writers 
    //    => _writers.Values;
    #endregion

    ///// <summary>
    ///// 添加成员写入器，过滤与参数重名的成员写入器
    ///// </summary>
    ///// <param name="writer"></param>
    ///// <returns></returns>
    //public bool AddWriter(IEmitMemberWriter writer)
    //{
    //    var name = writer.Name;
    //    if (_writers.ContainsKey(name) || _members.ContainsKey(name))
    //        return false;
    //    _writers.Add(name, writer);
    //    return true;
    //}
    /// <summary>
    /// 构造函数激活
    /// </summary>
    /// <param name="sourceType"></param>
    /// <returns></returns>
    public ConstructorActivator? CreateActivator(Type sourceType)
    {
        if (_parameters.Length == 0)
            return new ConstructorActivator(_instanceType, _method);
        //var readers = GetArguments(sourceType, _instanceType);
        //return new ParameterConstructorActivator(_options, _instanceType, _method, readers);
        return ParameterConstructorActivator.Create(_options, sourceType, _instanceType, _method, _parameters);
    }
}
