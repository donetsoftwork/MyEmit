using Hand.Cache;
using PocoEmit.Builders;
using PocoEmit.Configuration;

namespace PocoEmit.Cachers;

/// <summary>
/// 类型默认值缓存
/// </summary>
/// <param name="provider"></param>
public class TypeDefaultValueCacher(DefaultValueProvider provider)
     : CacheFactoryBase<Type, IExpressionCreator?>()
{
    #region 配置
    private readonly DefaultValueProvider _provider = provider;
    /// <summary>
    /// 默认值提供器
    /// </summary>
    public DefaultValueProvider Provider
        => _provider;
    #endregion
    /// <inheritdoc />
    #region CacheFactoryBase<Type, IExpressionCreator>
    protected override IExpressionCreator? CreateNew(in Type key)
        => _provider.BuildCore(key);
    #endregion
}