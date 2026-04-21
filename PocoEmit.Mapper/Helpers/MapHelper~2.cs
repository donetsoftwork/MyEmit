using Hand.Comparers;
using Hand.Maping;
using Hand.Reflection;
using PocoEmit.Activators;
using PocoEmit.Configuration;
using PocoEmit.Converters;
using PocoEmit.Maping;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace PocoEmit.Helpers;

/// <summary>
/// 映射辅助
/// </summary>
/// <typeparam name="TSource"></typeparam>
/// <typeparam name="TDest"></typeparam>
public partial class MapHelper<TSource, TDest>
{
    /// <summary>
    /// 映射辅助
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="memberSettings"></param>
    /// <param name="comparison"></param>
    /// <param name="autoRecognize"></param>
    internal MapHelper(IMapper mapper, IDictionary<string, string> memberSettings, StringComparison comparison, bool autoRecognize)
    {
        _mapper = mapper;
        var sourceType = typeof(TSource);
        var destType = typeof(TDest);

        _key = new(sourceType, destType);
        _memberSettings = memberSettings;
        _sourceRecognizer = new ExpandRecognizer(mapper.Recognizer, true, comparison, autoRecognize);
        _destRecognizer = new ExpandRecognizer(mapper.Recognizer, false, comparison, autoRecognize);
        if (autoRecognize)
        {
            _sourceRecognizer.AddPrefix(destType.Name);
            _destRecognizer.AddPrefix(sourceType.Name);
        }
        _matcher = new CustomMatcher(memberSettings, _sourceRecognizer, _destRecognizer);
        _mapper.Set(_key, _matcher);
    }
    /// <summary>
    /// 映射辅助
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="comparison"></param>
    /// <param name="autoRecognize"></param>
    public MapHelper(IMapper mapper, StringComparison comparison, bool autoRecognize = true)
        : this(mapper, new Dictionary<string, string>(CompareConverter.ToComparer(comparison)), comparison, autoRecognize)
    {
    } 
    private readonly IMapper _mapper;
    private readonly IDictionary<string, string> _memberSettings;
    private readonly ExpandRecognizer _sourceRecognizer;
    private readonly ExpandRecognizer _destRecognizer;
    private readonly IMemberMatch _matcher;
    private readonly PairTypeKey _key;
    #region 功能
    #region Member
    /// <summary>
    /// 映射
    /// </summary>
    /// <param name="sourceMemberName"></param>
    /// <param name="destMemberName"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> SetMemberMap(string sourceMemberName, string destMemberName)
    {
        _memberSettings[destMemberName] = sourceMemberName;
        return this;
    }
    #endregion
    #region Source
    /// <summary>
    /// 忽略源成员
    /// </summary>
    /// <param name="sourceMemberName"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> IgnoreSource(string sourceMemberName)
    {
        _sourceRecognizer.Ignore(sourceMemberName);
        return this;
    }
    /// <summary>
    /// 添加源前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> AddSourcePrefix(string prefix)
    {
        _sourceRecognizer.AddPrefix(prefix);
        return this;
    }
    /// <summary>
    /// 替换添加源前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="replacement"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> AddSourcePrefix(string prefix, string replacement)
    {
        _sourceRecognizer.AddPrefix(prefix, replacement);
        return this;
    }
    /// <summary>
    /// 添加源后缀
    /// </summary>
    /// <param name="suffix"></param>
    public MapHelper<TSource, TDest> AddSourceSuffix(string suffix)
    {
        _sourceRecognizer.AddSuffix(suffix);
        return this;
    }
    /// <summary>
    /// 替换源后缀
    /// </summary>
    /// <param name="suffix"></param>
    /// <param name="replacement"></param>
    public MapHelper<TSource, TDest> AddSourceSuffix(string suffix, string replacement)
    {
        _sourceRecognizer.AddSuffix(suffix, replacement);
        return this;
    }
    #endregion
    #region Dest
    /// <summary>
    /// 忽略目标成员
    /// </summary>
    /// <param name="destMemberName"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> IgnoreDest(string destMemberName)
    {
        _destRecognizer.Ignore(destMemberName);
        return this;
    }
    /// <summary>
    /// 添加目标前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> AddDestPrefix(string prefix)
    {
        _destRecognizer.AddPrefix(prefix);
        return this;
    }
    /// <summary>
    /// 替换目标前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="replacement"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> AddDestPrefix(string prefix, string replacement)
    {
        _destRecognizer.AddPrefix(prefix, replacement);
        return this;
    }
    /// <summary>
    /// 添加目标后缀
    /// </summary>
    /// <param name="suffix"></param>
    public MapHelper<TSource, TDest> AddDestSuffix(string suffix)
    {
        _destRecognizer.AddSuffix(suffix);
        return this;
    }
    /// <summary>
    /// 替换目标后缀
    /// </summary>
    /// <param name="suffix"></param>
    /// <param name="replacement"></param>
    public MapHelper<TSource, TDest> AddDestSuffix(string suffix, string replacement)
    {
        _destRecognizer.AddSuffix(suffix, replacement);
        return this;
    }
    #endregion
    #region Projection
    /// <summary>
    /// 添加投影器
    /// </summary>
    /// <param name="projection"></param>
    public MapHelper<TSource, TDest> AddDestProjection(IProjection<string> projection)
    {
        _destRecognizer.AddProjection(projection);
        return this;
    }
    /// <summary>
    /// 添加投影器
    /// </summary>
    /// <param name="projection"></param>
    public MapHelper<TSource, TDest> AddSourceProjection(IProjection<string> projection)
    {
        _sourceRecognizer.AddProjection(projection);
        return this;
    }
    #endregion
    #region Activator
    #region UseActivator
    /// <summary>
    /// 设置带参表达式来激活
    /// </summary>
    /// <param name="expression"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> UseActivator(Expression<Func<TSource, TDest>> expression)
    {
        _mapper.Set(_key, new DelegateActivator<TSource, TDest>((IPocoOptions)_mapper, expression));
        return this;
    }
    /// <summary>
    /// 设置表达式来激活
    /// </summary>
    /// <param name="expression"></param>
    /// <returns></returns>
    public MapHelper<TSource, TDest> UseActivator(Expression<Func<TDest>> expression)
    {
        _mapper.Set(_key, new DelegateActivator<TDest>(expression));
        return this;
    }
    #endregion
    /// <summary>
    /// 转化后成员检查配置
    /// </summary>
    /// <param name="checkAction"></param>
    public MapHelper<TSource, TDest> UseCheckAction(Action<TSource, TDest> checkAction)
    {
        _mapper.Set(_key, checkAction);
        return this;
    }
    #endregion
    #region Copier

    #endregion
    #region Converter
    /// <summary>
    /// 使用委托转化
    /// </summary>
    /// <param name="convertFunc"></param>
    /// <returns></returns>
    public IMapper UseConvertFunc(Expression<Func<TSource, TDest>> convertFunc)
    {
        _mapper.Set(_key, new FuncConverter((IPocoOptions)_mapper, _key, convertFunc));
        return _mapper;
    }
    #endregion
    #endregion
    #region Helper
    /// <summary>
    /// 映射源
    /// </summary>
    public SourceHelper Source
        => new(this, _sourceRecognizer);
    /// <summary>
    /// 映射目标
    /// </summary>
    public DestHelper Dest
        => new(this, _destRecognizer);
    #endregion
}
