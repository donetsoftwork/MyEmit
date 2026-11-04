using Hand.Reflection;
using PocoEmit.Activators;
using PocoEmit.Builders;
using PocoEmit.Cachers;
using PocoEmit.Converters;
using PocoEmit.Copies;
using PocoEmit.Maping;
using PocoEmit.Members;
using PocoEmit.Reflection;
using System.Collections.Concurrent;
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
        _activatorBundles = new ConcurrentDictionary<Type, ActivatorBundle?>(concurrencyLevel, options.MemberBundleCapacity);
        _copiers = new ConcurrentDictionary<PairTypeKey, IEmitCopier?>(concurrencyLevel, options.CopierCapacity);
        _copyConfiguration = new ConcurrentDictionary<PairTypeKey, IEmitCopier>(concurrencyLevel, options.CopierConfigurationCapacity);
        _activeConfiguration = new ConcurrentDictionary<Type, IEmitActivator>(concurrencyLevel, options.ActivatorConfigurationCapacity);
        _argumentActiveConfiguration = new ConcurrentDictionary<PairTypeKey, IEmitActivator>(concurrencyLevel, options.ArgumentActivatorConfigurationCapacity);
        _checkMembers = new ConcurrentDictionary<PairTypeKey, Delegate>();
        _matchConfiguration = new ConcurrentDictionary<PairTypeKey, IMemberMatch>(concurrencyLevel, options.MatchCapacity);
        _primitiveTypes = new ConcurrentDictionary<Type, bool>(concurrencyLevel, options.PrimitiveCapacity);
        _defaultValueConfiguration = new ConcurrentDictionary<Type, IExpressionCreator>(concurrencyLevel, options.DefaultValueCapacity);
        _defaultValueConfiguration.TryAdd(typeof(IMapper), ConstantBuilder.Create<IMapper>(this));
        _memberDefaultValueConfiguration = new ConcurrentDictionary<MemberInfo, IExpressionCreator>(concurrencyLevel, options.MemberDefaultValueCapacity);
        _contextConverters = new ConcurrentDictionary<PairTypeKey, IEmitContextConverter?>(concurrencyLevel, options.ContextConverterCapacity);
        _reflectionMethod = new DefaultReflectionMethod(options.ParameterCountDesc);
        _recognizer = new MapRecognizer(options.Comparison);
        _defaultMatcher = new MemberNameMatcher(_recognizer);
        ConvertBuilder = new ComplexConvertBuilder(this);
        _copierBuilder = new CopierBuilder(this);
        _copierFactory = new CopierFactory(this);
        _primitives = new PrimitiveConfiguration(this);
        _defaultValueProvider = new DefaultValueProvider(this);
        _cached = options.Cached;
        _activatorBundleCacher = new(this);
    }
    #region 配置
    private CopierBuilder _copierBuilder;
    private IReflectionMethod _reflectionMethod;
    /// <summary>
    /// 默认成员匹配
    /// </summary>
    protected IMemberMatch _defaultMatcher;
    /// <summary>
    /// 识别器
    /// </summary>
    private readonly MapRecognizer _recognizer;
    private readonly ActivatorBundleCacher _activatorBundleCacher;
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
    public IReflectionMethod ReflectionMethod
    {
        get => _reflectionMethod;
        internal set => _reflectionMethod = value;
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
    public MapRecognizer Recognizer 
        => _recognizer;
    /// <inheritdoc />
    public ActivatorBundleCacher ActivatorBundleCacher
        => _activatorBundleCacher;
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
    public virtual IEmitCopier? GetEmitCopier(in PairTypeKey key)
        => _copierFactory.Get(key);
    /// <summary>
    /// 是否基础类型
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public bool CheckPrimitive(Type type)
        => _primitives.Get(type);
    #region IReflectionMethod
    /// <inheritdoc />
    public virtual ConstructorInfo? GetConstructor(Type instanceType)
        => _reflectionMethod.GetConstructor(instanceType);
    /// <inheritdoc />
    public virtual MethodInfo? GetStaticMethod(Type declareType, Type sourceType, Type destType)
        => _reflectionMethod.GetStaticMethod(declareType, sourceType, destType);
    /// <inheritdoc />
    public virtual MethodInfo? GetInstanceMethod(Type declareType, Type destType)
        => _reflectionMethod.GetInstanceMethod(declareType, destType);
    #endregion
    /// <inheritdoc />
    public IEmitActivator? GetEmitActivator(in PairTypeKey key)
    {
        if (_argumentActiveConfiguration.TryGetValue(key, out var activator) || _activeConfiguration.TryGetValue(key.RightType, out activator))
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
