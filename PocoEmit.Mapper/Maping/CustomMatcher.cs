using Hand.Comparers;
using System.Collections.Generic;

namespace PocoEmit.Maping;

/// <summary>
/// 自定义匹配
/// </summary>
/// <param name="settings"></param>
/// <param name="sourceRecognizer"></param>
/// <param name="destRecognizer"></param>
public class CustomMatcher(IDictionary<string, string> settings, ExpandRecognizer sourceRecognizer, ExpandRecognizer destRecognizer)
    : MemberNameMatcher(sourceRecognizer)
{
    #region 配置
    private readonly IDictionary<string, string> _settings = settings;
    private readonly ExpandRecognizer _sourceRecognizer = sourceRecognizer;
    private readonly ExpandRecognizer _destRecognizer = destRecognizer;

    /// <summary>
    /// 设置
    /// </summary>
    public IDictionary<string, string> Settings
        => _settings;
    /// <summary>
    /// 源成员识别器
    /// </summary>
    public new ExpandRecognizer Recognizer
        => _sourceRecognizer;
    /// <summary>
    /// 目标成员识别器
    /// </summary>
    public ExpandRecognizer DestRecognizer
        => _destRecognizer;
    #endregion
    /// <inheritdoc />
    public override IDictionary<string, TMember> RecognizeDest<TMember>(IDictionary<string, TMember> members)
        => _destRecognizer.Recognize(members);
    /// <inheritdoc />
    protected override IEnumerable<string> SelectNames<TMember>(IDictionary<string, TMember> members, TMember member)
    {
        if (_settings.Count == 0)
            return base.SelectNames(members, member);
        return CheckAlias(base.SelectNames(members, member), _settings, CompareConverter.GetComparer(members));
    }
    /// <summary>
    /// 别名处理
    /// </summary>
    /// <param name="names"></param>
    /// <param name="settings"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static IEnumerable<string> CheckAlias(IEnumerable<string> names, IDictionary<string, string> settings, IEqualityComparer<string> comparer)
    {
        // 排重
        var aliases = new HashSet<string>(comparer);
        foreach (var name in names)
        {
            // 优先别名
            if (settings.TryGetValue(name, out var alias) && !aliases.Contains(alias))
            {
                yield return alias;
                aliases.Add(alias);
            }
        }
        foreach (var name in names)
        {
            if (aliases.Contains(name))
                continue;
            yield return name;
            aliases.Add(name);
        }
    }
}
