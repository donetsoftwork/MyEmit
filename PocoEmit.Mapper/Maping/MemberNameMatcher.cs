using PocoEmit.Members;
using System;
using System.Collections.Generic;

namespace PocoEmit.Maping;

/// <summary>
/// 成员名匹配
/// </summary>
/// <param name="recognizer"></param>
public class MemberNameMatcher(Recognizer recognizer)
    : IMemberMatch
{
    #region 配置
    private readonly StringComparison _comparison = recognizer.Comparison;
    private readonly Recognizer _recognizer = recognizer;
    /// <summary>
    /// 识别器
    /// </summary>
    public Recognizer Recognizer 
        => _recognizer;
    /// <summary>
    /// 匹配器
    /// </summary>
    public StringComparison Comparison
        => _comparison;
    #endregion
    /// <summary>
    /// 识别目标(属性写或参数)
    /// </summary>
    /// <param name="members"></param>
    /// <returns></returns>
    public virtual IDictionary<string, TMember> RecognizeDest<TMember>(IDictionary<string, TMember> members)
         where TMember : IMember
        => _recognizer.Recognize(members);
    /// <summary>
    /// 识别数据源
    /// </summary>
    /// <param name="readers"></param>
    /// <returns></returns>
    public virtual IDictionary<string, IEmitMemberReader> RecognizeSource(IDictionary<string, IEmitMemberReader> readers)
        => _recognizer.Recognize(readers);
    /// <summary>
    /// 查找读取器
    /// </summary>
    /// <typeparam name="TMember"></typeparam>
    /// <param name="readers"></param>
    /// <param name="members"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public virtual IEnumerable<IEmitMemberReader> SelectReader<TMember>(IDictionary<string, IEmitMemberReader> readers, IDictionary<string, TMember> members, TMember member)
         where TMember : IMember
    {
        foreach (var name in SelectNames(members, member))
        {
            if(readers.TryGetValue(name, out var reader))
                yield return reader;
        }
    }
    /// <summary>
    /// 查找别名
    /// </summary>
    /// <typeparam name="TMember"></typeparam>
    /// <param name="members"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    protected virtual IEnumerable<string> SelectNames<TMember>(IDictionary<string, TMember> members, TMember member)
        where TMember : IMember
    {
        foreach (var item in members)
        {
            if (member.Equals(item.Value))
                yield return item.Key;
        }
    }
}
