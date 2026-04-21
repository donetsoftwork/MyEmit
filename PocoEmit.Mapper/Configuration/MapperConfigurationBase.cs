using Hand.Creational;
using Hand.Reflection;
using PocoEmit.Activators;
using PocoEmit.Builders;
using PocoEmit.Converters;
using PocoEmit.Copies;
using PocoEmit.Maping;
using PocoEmit.Reflection;
using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Configuration;

/// <summary>
/// 映射配置基类
/// </summary>
public abstract partial class MapperConfigurationBase
    : ConfigurationBase
    , IMapperOptions
{
    /// <summary>
    /// 映射配置基类
    /// </summary>
    public MapperConfigurationBase(MapperOptions options)
        : base(options)
    {
        // 初始化配置
        var concurrencyLevel = options.ConcurrencyLevel;

        _copiers = new ConcurrentDictionary<PairTypeKey, IEmitCopier>(concurrencyLevel, options.CopierCapacity);
        _copyConfiguration = new ConcurrentDictionary<PairTypeKey, IEmitCopier>(concurrencyLevel, options.CopierConfigurationCapacity);
        _activeConfiguration = new ConcurrentDictionary<Type, IEmitActivator>(concurrencyLevel, options.ActivatorConfigurationCapacity);
        _argumentActiveConfiguration = new ConcurrentDictionary<PairTypeKey, IEmitActivator>(concurrencyLevel, options.ArgumentActivatorConfigurationCapacity);
        _checkMembers = new ConcurrentDictionary<PairTypeKey, Delegate>();
        _matchConfiguration = new ConcurrentDictionary<PairTypeKey, IMemberMatch>(concurrencyLevel, options.MatchCapacity);
        _primitiveTypes = new ConcurrentDictionary<Type, bool>(concurrencyLevel, options.PrimitiveCapacity);
        _defaultValueConfiguration = new ConcurrentDictionary<Type, ICreator<Expression>>(concurrencyLevel, options.DefaultValueCapacity);
        _defaultValueConfiguration.TryAdd(typeof(IMapper), ConstantBuilder.Create<IMapper>(this));
        _memberDefaultValueConfiguration = new ConcurrentDictionary<MemberInfo, ICreator<Expression>>(concurrencyLevel, options.MemberDefaultValueCapacity);
        _contextConverters = new ConcurrentDictionary<PairTypeKey, IEmitContextConverter>(concurrencyLevel, options.ContextConverterCapacity);
        _reflectionConstructor = DefaultReflectionConstructor.Default;        
        _recognizer = new Recognizer(options.Comparison);
        _defaultMatcher = new MemberNameMatcher(_recognizer);                
        ConvertBuilder = new ComplexConvertBuilder(this);
        _copierBuilder = new CopierBuilder(this);
        _copierFactory = new CopierFactory(this);
        _primitives = new PrimitiveConfiguration(this);
        _defaultValueProvider = new DefaultValueProvider(this);
        _cached = options.Cached;
    }
    #region 配置
    private CopierBuilder _copierBuilder;
    private IReflectionConstructor _reflectionConstructor;
    /// <summary>
    /// 默认成员匹配
    /// </summary>
    protected IMemberMatch _defaultMatcher;
    /// <summary>
    /// 识别器
    /// </summary>
    private readonly Recognizer _recognizer;
    /// <summary>
    /// 复制器
    /// </summary>
    private readonly CopierFactory _copierFactory;
    /// <summary>
    /// 基础类型配置
    /// </summary>
    private readonly PrimitiveConfiguration _primitives;
    /// <summary>
    /// 默认值提供器
    /// </summary>
    private DefaultValueProvider _defaultValueProvider;
    /// <summary>
    /// 被缓存状态
    /// </summary>
    private readonly ComplexCached _cached;
    /// <summary>
    /// 反射获取构造函数
    /// </summary>
    public IReflectionConstructor ReflectionConstructor
    {
        get => _reflectionConstructor;
        internal set => _reflectionConstructor = value;
    }
    #endregion
    #region IMapperOptions
    /// <inheritdoc />
    public IMemberMatch DefaultMatcher
    {
        get => _defaultMatcher;
        set => _defaultMatcher = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <inheritdoc />
    public Recognizer Recognizer 
        => _recognizer;
    /// <inheritdoc />
    public CopierBuilder CopierBuilder 
    { 
        get => _copierBuilder; 
        internal set => _copierBuilder = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>
    /// 默认值构造器
    /// </summary>
    public DefaultValueProvider DefaultValueProvider
    {
        get => _defaultValueProvider;
        internal set => _defaultValueProvider = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <inheritdoc />
    public ComplexCached Cached
        => _cached;
    #endregion
    #region 功能
    /// <summary>
    /// 获取Emit类型复制器
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public virtual IEmitCopier GetEmitCopier(in PairTypeKey key)
        => _copierFactory.Get(key);
    /// <summary>
    /// 是否基础类型
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public bool CheckPrimitive(Type type)
        => _primitives.Get(type);
    /// <inheritdoc />
    public virtual ConstructorInfo GetConstructor(Type instanceType)
        => _reflectionConstructor.GetConstructor(instanceType);
    /// <inheritdoc />
    public IEmitActivator GetEmitActivator(in PairTypeKey key)
    {
        if (_argumentActiveConfiguration.TryGetValue(key, out IEmitActivator activator) || _activeConfiguration.TryGetValue(key.RightType, out activator))
            return activator;
        return activator;
    }
    ///// <summary>
    ///// 获取默认值构建器
    ///// </summary>
    ///// <param name="destType"></param>
    ///// <returns></returns>
    //public IBuilder<Expression> GetDefaultValueBuilder(Type destType)
    //{
    //    _defaultValueConfiguration.TryGetValue(destType, out IBuilder<Expression> builder);
    //    return builder;
    //}
    ///// <summary>
    ///// 
    ///// </summary>
    ///// <param name="member"></param>
    ///// <param name="builder"></param>
    ///// <returns></returns>
    //public bool TryGetDefaultValue(IEmitMemberWriter member, out IBuilder<Expression> builder)
    //    => _memberDefaultValueConfiguration.TryGetValue(member.Info, out builder) || _defaultValueConfiguration.TryGetValue(member.ValueType, out builder);
    ///// <inheritdoc />
    //public Expression CreateDefault(Type destType)
    //{
    //    if (_defaultValueConfiguration.TryGetValue(destType, out IBuilder<Expression> builder))
    //        return builder.Build();
    //    return null;
    //}
    ///// <summary>
    ///// 构造默认值
    ///// </summary>
    ///// <param name="member"></param>
    ///// <returns></returns>
    //public IBuilder<Expression> CreateDefault(IMember member)
    //    => _defaultValueBuilder.Build(member);
    #endregion
}
