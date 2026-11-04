using Hand.Comparers;
using Hand.Maping;
using Hand.Rule;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PocoEmit.Maping;

/// <summary>
/// 扩展识别器
/// </summary>
public class ExpandRecognizer
    : MapRecognizer
{
    /// <summary>
    /// 扩展识别器
    /// </summary>
    /// <param name="inner"></param>
    /// <param name="filterSource"></param>
    /// <param name="comparison"></param>
    /// <param name="inherit"></param>
    public ExpandRecognizer(MapRecognizer inner, bool filterSource, StringComparison comparison, bool inherit = true)
        : base(comparison, [], [])
    {
        _filterSource = filterSource;
        _comparer = CompareConverter.ToComparer(comparison);
        if (inherit)
        {
            foreach (var item in inner.Prefixes)
            {
                AddPrefix(item, comparison);
            }
            foreach (var item in inner.Suffixes)
            {
                AddSuffix(item, comparison);
            }
        }
    }
    #region 配置
    private readonly bool _filterSource;
    private readonly HashSet<string> _ignoreNames = [];
    private readonly IEqualityComparer<string> _comparer;
    private readonly List<IProjection<string>> _prefixProjections = [];
    private readonly List<IProjection<string>> _suffixProjections = [];
    private readonly List<IProjection<string>> _projections = [];
    /// <summary>
    /// 忽略名
    /// </summary>
    public IEnumerable<string> IgnoreNames
        => _ignoreNames;
    /// <summary>
    /// 源上过滤(否则过滤结果)
    /// </summary>
    public bool FilterSource
        => _filterSource;
    #endregion
    /// <summary>
    /// 忽略
    /// </summary>
    /// <param name="name"></param>
    public void Ignore(string name)
    {
        if (_ignoreNames.Contains(name))
            return;
        _ignoreNames.Add(name);
    }
    #region Prefix
    /// <summary>
    /// 添加前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public bool AddPrefix(string prefix, StringComparison comparison)
    {
        if (base.AddPrefix(prefix))
        {
            _prefixProjections.Add(Projection.RemovePrefix(prefix, comparison));
            return true;
        }
        return false;
    }
    /// <inheritdoc />
    public override bool AddPrefix(string prefix)
        => AddPrefix(prefix, _comparison);
    /// <summary>
    /// 替换前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="replacement"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public bool AddPrefix(string prefix, string replacement, StringComparison comparison)
    {
        if (base.AddPrefix(prefix))
        {
            _prefixProjections.Add(Projection.ReplacePrefix(prefix, replacement, comparison));
            return true;
        }
        return false;
    }
    /// <summary>
    /// 替换前缀
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="replacement"></param>
    /// <returns></returns>
    public bool AddPrefix(string prefix, string replacement)
        => AddPrefix(prefix, replacement, _comparison);
    ///// <summary>
    ///// 清空前缀
    ///// </summary>
    //public void ClearPrefix()
    //{
    //    _prefixes.Clear();
    //    _prefixProjections.Clear();
    //}
    #endregion
    #region AddSuffix
    /// <summary>
    /// 添加前缀
    /// </summary>
    /// <param name="suffix"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public bool AddSuffix(string suffix, StringComparison comparison)
    {
        if (base.AddSuffix(suffix))
        {
            _suffixProjections.Add(Projection.RemoveSuffix(suffix, comparison));
            return true;
        }
        return false;
    }
    /// <inheritdoc />
    public override bool AddSuffix(string suffix)
        => AddSuffix(suffix, _comparison);
    /// <summary>
    /// 替换后缀
    /// </summary>
    /// <param name="suffix"></param>
    /// <param name="replacement"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public bool AddSuffix(string suffix, string replacement, StringComparison comparison)
    {
        if (base.AddSuffix(suffix))
        {
            _suffixProjections.Add(Projection.ReplaceSuffix(suffix, replacement, comparison));
            return true;
        }
        return false;
    }
    /// <summary>
    /// 替换后缀
    /// </summary>
    /// <param name="suffix"></param>
    /// <param name="replacement"></param>
    /// <returns></returns>
    public bool AddSuffix(string suffix, string replacement)
        => AddSuffix(suffix, replacement, _comparison);
    ///// <summary>
    ///// 清空后缀
    ///// </summary>
    //public void ClearSuffix()
    //{
    //    _suffixes.Clear();
    //    _suffixProjections.Clear();
    //}
    #endregion
    #region Projection
    /// <summary>
    /// 添加投影器
    /// </summary>
    /// <param name="projection"></param>
    public void AddProjection(IProjection<string> projection)
        => _projections.Add(projection);
    /// <inheritdoc />
    protected override IProjection<string>[] CreatePrefixProjections()
        => [.. _prefixProjections];
    /// <inheritdoc />
    protected override IProjection<string>[] CreateSuffixProjections()
        => [.. _suffixProjections];
    /// <inheritdoc />
    public override IEnumerable<IProjection<string>> CheckProjections()
    {
        if (_projections.Count == 0)
            return base.CheckProjections();
        return base.CheckProjections()
            .Concat(_projections);
    }
    #endregion
    #region IRecognizer
    /// <inheritdoc />
    public override IDictionary<string, TMember> Recognize<TMember>(IDictionary<string, TMember> members)
    {
        if (_ignoreNames.Count == 0)
            return base.Recognize(members);

        var validation = Logic.Included(_ignoreNames);
        // 源上过滤
        if (_filterSource)
            return base.Recognize(Filter(members, validation, _comparer));
        // 结果过滤
        return Filter(base.Recognize(members), validation, _comparer);
    }
    #endregion
    /// <summary>
    /// 过滤
    /// </summary>
    /// <typeparam name="TMember"></typeparam>
    /// <param name="members"></param>
    /// <param name="filter"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static IDictionary<string, TMember> Filter<TMember>(IDictionary<string, TMember> members, IValidation<string> filter, IEqualityComparer<string> comparer)
    {
        int count = members.Count;
        if (count == 0)
            return members;
        var result = new Dictionary<string, TMember>(count, comparer);
        foreach (var name in members.Keys)
        {
            if (filter.Validate(name))
                continue;
            result[name] = members[name];
        }
        return result;
    }
}
