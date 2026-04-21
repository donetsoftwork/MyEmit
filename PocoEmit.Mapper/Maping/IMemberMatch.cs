using PocoEmit.Members;
using System;
using System.Collections.Generic;

namespace PocoEmit.Maping;

/// <summary>
/// 成员匹配
/// </summary>
public interface IMemberMatch
{
    /// <summary>
    /// 匹配器
    /// </summary>
    StringComparison Comparison { get; }
    ///// <summary>
    ///// 筛选
    ///// </summary>
    ///// <param name="recognizer"></param>
    ///// <param name="sources"></param>
    ///// <param name="dest"></param>
    ///// <returns></returns>
    //IEnumerable<IEmitMemberReader> Select(IRecognizer recognizer, IEnumerable<IEmitMemberReader> sources, IMember dest);
    /// <summary>
    /// 识别数据源
    /// </summary>
    /// <param name="readers"></param>
    /// <returns></returns>
    IDictionary<string, IEmitMemberReader> RecognizeSource(IDictionary<string, IEmitMemberReader> readers);
    /// <summary>
    /// 识别目标(属性写或参数)
    /// </summary>
    /// <param name="members"></param>
    /// <returns></returns>
    IDictionary<string, TMember> RecognizeDest<TMember>(IDictionary<string, TMember> members)
         where TMember : IMember;
    /// <summary>
    /// 查找读取器
    /// </summary>
    /// <typeparam name="TMember"></typeparam>
    /// <param name="readers"></param>
    /// <param name="members"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    IEnumerable<IEmitMemberReader> SelectReader<TMember>(IDictionary<string, IEmitMemberReader> readers, IDictionary<string, TMember> members, TMember member)
         where TMember : IMember;
}
