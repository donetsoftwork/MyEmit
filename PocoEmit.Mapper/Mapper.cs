using PocoEmit.Configuration;

namespace PocoEmit;

/// <summary>
/// 对象映射配置
/// </summary>
public sealed class Mapper : MapperConfigurationBase
{
    /// <summary>
    /// 对象映射配置
    /// </summary>
    /// <param name="options"></param>
    private Mapper(MapperOptions options)
        : base(options) 
    {
    }
    #region Create
    /// <summary>
    /// 构造映射器
    /// </summary>
    /// <returns></returns>
    public static IMapper Create()
        => Create(new MapperOptions());
    /// <summary>
    /// 构造映射器
    /// </summary>
    /// <returns></returns>
    public static IMapper Create(MapperOptions options)
    {
        _globalOptions?.Invoke(options);
        var mapper = new Mapper(options);
        _globalPostConfiguration?.Invoke(mapper);
        return mapper;
    }
    #endregion
    #region Global
    /// <summary>
    /// 全局配置
    /// </summary>
    private static Action<MapperOptions>? _globalOptions;
    /// <summary>
    /// 全局配置
    /// </summary>
    private static Action<IMapper>? _globalPostConfiguration;
    /// <summary>
    /// 全局配置
    /// </summary>
    public static event Action<MapperOptions> GlobalConfigure
    {
        add { _globalOptions += value; }
        remove { _globalOptions -= value; }
    }
    /// <summary>
    /// 全局配置
    /// </summary>
    public static event Action<IMapper> GlobalPostConfigure
    {
        add { _globalPostConfiguration += value; }
        remove { _globalPostConfiguration -= value; }
    }
    ///// <summary>
    ///// 全局配置
    ///// </summary>
    ///// <param name="options"></param>
    //public static void GlobalOptions(Action<MapperOptions> options)
    //{
    //    if (options is null)
    //        return;
    //    if (_globalPostConfiguration is null)
    //        _globalOptions = options;
    //    else
    //        _globalOptions += options;
    //}
    ///// <summary>
    ///// 全局配置
    ///// </summary>
    ///// <param name="configuration"></param>
    //public static void GlobalConfigure(Action<IMapper> configuration)
    //{
    //    if (configuration is null)
    //        return;
    //    if (_globalPostConfiguration is null)
    //        _globalPostConfiguration = configuration;
    //    else
    //        _globalPostConfiguration += configuration;
    //}
    #endregion
    #region Default
    /// <summary>
    /// 默认实例
    /// </summary>
    public static IMapper Default
        => Inner.Default;
    /// <summary>
    /// 内部延迟初始化
    /// </summary>
    sealed class Inner
    {
        /// <summary>
        /// Emit全局配置
        /// </summary>
        internal static readonly IMapper Default = Create();
    }
    #endregion
}
