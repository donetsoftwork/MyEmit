using Hand.Cache;
using Hand.Configuration;
using Hand.Creational;
using Hand.Reflection;
using PocoEmit.Activators;
using PocoEmit.Builders;
using PocoEmit.Cachers;
using PocoEmit.Converters;
using PocoEmit.Copies;
using PocoEmit.Maping;
using PocoEmit.Members;
using PocoEmit.Reflection;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Configuration;

/// <summary>
///  映射配置接口
/// </summary>
public interface IMapperOptions
    : IPocoOptions
    , IMapper
    , ICacher<Type, ActivatorBundle?>
    , ICacher<PairTypeKey, IEmitCopier?>
    , ICacher<Type, bool>
    , IReflectionMethod
    , ICacher<PairTypeKey, IEmitContextConverter?>
    , IConfiguration<Type, IExpressionCreator>
    , IConfiguration<MemberInfo, IExpressionCreator>
{
    /// <summary>
    /// 激活信息缓存器
    /// </summary>
    ActivatorBundleCacher ActivatorBundleCacher { get; }
    /// <summary>
    /// 复制构造器
    /// </summary>
    CopierBuilder CopierBuilder { get; }
    /// <summary>
    /// 默认成员匹配
    /// </summary>
    IMemberMatch DefaultMatcher { get; }
    /// <summary>
    /// 默认值提供器
    /// </summary>
    DefaultValueProvider DefaultValueProvider { get; }
    /// <summary>
    /// 获取Emit类型激活器
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    IEmitActivator? GetEmitActivator(in PairTypeKey key);
    /// <summary>
    /// 获取转化后成员检查配置
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    Delegate? GetCheckMembers(in PairTypeKey key);
    /// <summary>
    /// 是否基础类型
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    bool CheckPrimitive(Type type);
    /// <summary>
    /// 被缓存状态
    /// </summary>
    ComplexCached Cached { get; }
}
