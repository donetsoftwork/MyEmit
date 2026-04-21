using Hand.Reflection;
using PocoEmit.Collections;
using PocoEmit.Configuration;
using PocoEmit.Copies;
using PocoEmit.Members;
using System.Collections.Generic;

namespace PocoEmit.Builders;

/// <summary>
/// 同类型复制器构建器
/// </summary>
/// <param name="options"></param>
public class CopyToSelf(IMapperOptions options)
    : CopierBuilderBase(options)
{
    /// <inheritdoc />
    public override void CheckMembers(in PairTypeKey key, IDictionary<string, IEmitMemberWriter> destMembers, ICollection<IMemberConverter> converters)
    {
        var readerCacher = MemberContainer.Instance.MemberReaderCacher;
        foreach (var writer in destMembers.Values)
        {
            var reader = readerCacher.Get(writer.Info);
            if (reader is null)
                continue;
            var converter = _options.GetEmitConverter(reader.ValueType, writer.ValueType);
            if (converter is null)
                continue;
            converters.Add(new MemberConverter(_options, reader, writer, converter));
        }
    }
}
