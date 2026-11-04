using Hand.Cache;
using System.Collections.Generic;

namespace PocoEmit.Collections;

/// <summary>
/// 成员集合
/// </summary>
/// <typeparam name="TMember"></typeparam>
/// <param name="members"></param>
public class MemberCollection<TMember>(IDictionary<string, TMember> members)
    : ICacher<string, TMember>
{
    #region 配置
    /// <summary>
    /// 成员字典
    /// </summary>
    protected readonly IDictionary<string, TMember> _members = members;
    #endregion
    /// <inheritdoc />
    public bool ContainsKey(in string key)
        => _members.ContainsKey(key);
    /// <inheritdoc />
    public void Save(in string key, TMember value)
    {
        //_members.TryAdd(key, value);
    }
    /// <inheritdoc />
    public bool TryGetCache(in string key, out TMember? cached)
        => _members.TryGetValue(key, out cached);
}
