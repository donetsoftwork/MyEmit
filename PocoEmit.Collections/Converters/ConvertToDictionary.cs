using PocoEmit.Collections.Bundles;
using PocoEmit.Complexes;
using PocoEmit.Configuration;
using PocoEmit.Dictionaries;

namespace PocoEmit.Converters;

/// <summary>
/// 转化为字典
/// </summary>
/// <param name="options"></param>
public class ConvertToDictionary(IMapperOptions options)
{
    #region 配置
    private readonly IMapperOptions _options = options;
    /// <summary>
    /// 配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    #endregion
    /// <summary>
    /// 转化为字典
    /// </summary>
    /// <param name="sourceType"></param>
    /// <param name="isInterface"></param>
    /// <param name="destType"></param>
    /// <param name="destBundle"></param>
    /// <returns></returns>
    public IEmitComplexConverter? ToDictionary(Type sourceType, bool isInterface, Type destType, DictionaryBundle destBundle)
    {
        var builder = _options.GetCollectionCopier();
        if (builder is null)
            return null;
        var copier = builder.DictionaryCopier
            .Create(sourceType, destType, destBundle);
        if (copier is null)
            return null;
        return _options.CreateDictionaryConverter(sourceType, isInterface, destType, destBundle.KeyType, destBundle.ValueType, copier);
    }
}
