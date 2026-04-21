using Hand.Maping;
using PocoEmit.Members;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PocoEmit.Maping;

/// <summary>
/// 识别器
/// </summary>
public class Recognizer(StringComparison comparison, HashSet<string> prefixes, HashSet<string> suffixes)
{
    /// <summary>
    /// 识别器
    /// </summary>
    /// <param name="comparison"></param>
    public Recognizer(StringComparison comparison)
        : this(comparison, [], [])
    {
    }
    #region 配置
    /// <summary>
    /// 匹配器
    /// </summary>
    protected readonly StringComparison _comparison = comparison;
    /// <summary>
    /// 前缀
    /// </summary>
    protected readonly HashSet<string> _prefixes = prefixes;
    /// <summary>
    /// 后缀
    /// </summary>
    protected readonly HashSet<string> _suffixes = suffixes;
    /// <inheritdoc />
    public IEnumerable<string> Prefixes
        => _prefixes;
    /// <inheritdoc />
    public IEnumerable<string> Suffixes 
        => _suffixes;
    /// <summary>
    /// 匹配器
    /// </summary>
    public StringComparison Comparison
        => _comparison;
    #endregion
    /// <inheritdoc />
    public virtual bool AddPrefix(string prefix)
    {
        if (_prefixes.Contains(prefix))
            return false;
        _prefixes.Add(prefix);
        return true;
    }
    /// <inheritdoc />
    public virtual bool AddSuffix(string suffix)
    {
        if (_suffixes.Contains(suffix))
            return false;
        _suffixes.Add(suffix);
        return true;
    }
    /// <summary>
    /// 构造所有投影器
    /// </summary>
    /// <returns></returns>
    public virtual IEnumerable<IProjection<string>> CheckProjections()
    {
        var prefixProjections = CreatePrefixProjections();
        if (prefixProjections.Length > 0)
            yield return prefixProjections.ToFirstReturn();
        var suffixProjections = CreateSuffixProjections();
        if(suffixProjections.Length > 0)
            yield return suffixProjections.ToFirstReturn();
    }
    /// <summary>
    /// 构造前缀投影
    /// </summary>
    /// <returns></returns>
    protected virtual IProjection<string>[] CreatePrefixProjections()
        => CreatePrefixProjections([.. Prefixes], _comparison);
    /// <summary>
    /// 构造后缀投影
    /// </summary>
    /// <returns></returns>
    protected virtual IProjection<string>[] CreateSuffixProjections()
        => CreateSuffixProjections([.. Suffixes], _comparison);
    /// <summary>
    /// 构造前缀投影
    /// </summary>
    /// <param name="prefixes"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public static IProjection<string>[] CreatePrefixProjections(string[] prefixes, StringComparison comparison)
    {
        var count = prefixes.Length;
        var list = new IProjection<string>[count];
        for (var i = 0; i < count; i++)
        {
            list[i] = Projection.RemovePrefix(prefixes[i], comparison);
        }
        return list;
    }
    /// <summary>
    /// 构造后缀投影
    /// </summary>
    /// <param name="suffixes"></param>
    /// <param name="comparison"></param>
    /// <returns></returns>
    public static IProjection<string>[] CreateSuffixProjections(string[] suffixes, StringComparison comparison)
    {
        var count = suffixes.Length;
        var list = new IProjection<string>[count];
        for (var i = 0; i < count; i++)
        {
            list[i] = Projection.RemoveSuffix(suffixes[i], comparison);
        }
        return list;
    }
    /// <inheritdoc />
    public virtual IDictionary<string, TMember> Recognize<TMember>(IDictionary<string, TMember> members)
         where TMember : IMember
    {
        var projections = CheckProjections().ToArray();
        if(projections.Length == 0)
            return members;
        // 交叉投影(保留所有源规则)
        return projections.Cross(members);
    }
}
