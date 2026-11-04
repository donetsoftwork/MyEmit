using Hand;
using Hand.Cache;
using PocoEmit.Configuration;
using PocoEmit.Members;

namespace PocoEmit.Cachers;

/// <summary>
/// 激活信息缓存器
/// </summary>
/// <param name="options"></param>
public class ActivatorBundleCacher(IMapperOptions options)
     : CacheFactoryBase<Type, ActivatorBundle?>(options)
{
    #region 配置
    private readonly IMapperOptions _options = options;
    /// <summary>
    /// 默认值提供器
    /// </summary>
    public IMapperOptions Options
        => _options;
    #endregion
    /// <inheritdoc />
    #region CacheFactoryBase<Type, ActivatorBundle>
    protected override ActivatorBundle? CreateNew(in Type key)
    {
        var constructor = _options.GetConstructor(key);
        if (constructor is null)
            return null;
        var parameters = constructor.GetParameters();
        var dictionary = parameters.ToDictionary(p => p.Name!, StringComparer.OrdinalIgnoreCase);
        //var members = _options.MemberCacher
        //    .Get(key).EmitWriters
        //    .Except(dictionary.Keys);
        return new ActivatorBundle(_options, key, constructor, parameters, dictionary/*, members*/);
    }
    #endregion
}