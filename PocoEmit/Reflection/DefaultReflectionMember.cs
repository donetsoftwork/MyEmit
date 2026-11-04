using PocoEmit.Collections;
using PocoEmit.Members;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PocoEmit.Reflection;

/// <summary>
/// 默认反射成员
/// </summary>
public class DefaultReflectionMember(StringComparer comparer, bool includeField = true)
    : IReflectionMember
{
    /// <summary>
    /// 默认反射成员
    /// </summary>
    public DefaultReflectionMember()
        : this(StringComparer.OrdinalIgnoreCase, true)
    {
    }
    #region 配置
    private readonly StringComparer _comparer = comparer;
    private readonly bool _includeField = includeField;
    /// <summary>
    /// 成员名比较器
    /// </summary>
    public StringComparer Comparer
        => _comparer;
    /// <summary>
    /// 是否包含字段
    /// </summary>
    public bool IncludeField
        => _includeField;
    #endregion
    private static readonly char[] _fieldTrimChars = ['_'];
    /// <inheritdoc />
    public MemberBundle GetMembers(Type instanceType)
    {
        HashSet<Type> memberTypes = [];
        Dictionary<string, MemberInfo> readMembers = new(_comparer);
        Dictionary<string, MemberInfo> writeMembers = new(_comparer);
        foreach (var property in GetProperties(instanceType))
        {
            if(property.GetIndexParameters().Length > 0)
                continue;
            var name = property.Name;
            if (property.CanRead && !readMembers.ContainsKey(name))
                readMembers.Add(name, property);
            if (property.CanWrite && !writeMembers.ContainsKey(name))
                writeMembers.Add(name, property);
        }
        if(_includeField)
        {
            foreach (var field in GetFields(instanceType))
            {
                var name = field.Name.TrimStart(_fieldTrimChars);
                if (!readMembers.ContainsKey(name))
                    readMembers.Add(name, field);
                if (!writeMembers.ContainsKey(name))
                    writeMembers.Add(name, field);
            }
        }
        List<IEmitMemberReader> readers = [];
        CheckReader(readers, readMembers.Values);
        List<IEmitMemberWriter> writers = [];
        CheckWriter(writers, writeMembers.Values);
        return new MemberBundle(readMembers, readers.ToDictionary(m => m.Name, m => m, _comparer), writeMembers, writers.ToDictionary(m => m.Name, m => m, _comparer));
    }
    /// <summary>
    /// 处理读取器
    /// </summary>
    /// <param name="readers"></param>
    /// <param name="members"></param>
    private static void CheckReader(List<IEmitMemberReader> readers, IEnumerable<MemberInfo> members)
    {
        var readerCacher = MemberContainer.Instance.MemberReaderCacher;
        foreach (var member in members)
        {
            var reader = readerCacher.Get(member);
            if (reader is null)
                continue;
            readers.Add(reader);
        }
    }
    /// <summary>
    /// 处理写入器
    /// </summary>
    /// <param name="writers"></param>
    /// <param name="members"></param>
    private static void CheckWriter(List<IEmitMemberWriter> writers, IEnumerable<MemberInfo> members)
    {
        var writerCacher = MemberContainer.Instance.MemberWriterCacher;
        foreach (var member in members)
        {
            var writer = writerCacher.Get(member);
            if (writer is null)
                continue;
            writers.Add(writer);
        }
    }
    /// <summary>
    /// 获取所有属性
    /// </summary>
    /// <param name="instanceType"></param>
    /// <returns></returns>
    protected virtual IEnumerable<PropertyInfo> GetProperties(Type instanceType)
        => instanceType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
    /// <summary>
    /// 获取所有字段
    /// </summary>
    /// <param name="instanceType"></param>
    /// <returns></returns>
    protected virtual IEnumerable<FieldInfo> GetFields(Type instanceType)
        => instanceType.GetFields(BindingFlags.Instance | BindingFlags.Public);
    /// <summary>
    /// 默认反射成员实例
    /// </summary>
    public static readonly DefaultReflectionMember Default = new();
}
