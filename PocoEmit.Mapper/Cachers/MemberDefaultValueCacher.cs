using Hand.Cache;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using PocoEmit.Members;

namespace PocoEmit.Cachers;

/// <summary>
/// 属性默认值
/// </summary>
/// <param name="provider"></param>
public class MemberDefaultValueCacher(DefaultValueProvider provider)
     : CacheFactoryBase<IEmitMemberWriter, IExpressionCreator?>()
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
    #region CacheFactoryBase<IEmitMemberWriter, IExpressionCreator>
    protected override IExpressionCreator? CreateNew(in IEmitMemberWriter key)
        => _provider.BuildCore(key);
    #endregion
}