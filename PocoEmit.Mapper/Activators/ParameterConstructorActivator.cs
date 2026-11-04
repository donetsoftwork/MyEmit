using Hand.Comparers;
using PocoEmit.Builders;
using PocoEmit.Complexes;
using PocoEmit.Configuration;
using PocoEmit.Members;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Activators;

/// <summary>
/// 含参构造函数激活
/// </summary>
/// <param name="options">映射配置</param>
/// <param name="returnType">返回类型</param>
/// <param name="constructor">构造函数</param>
/// <param name="readers">参数</param>
public class ParameterConstructorActivator(IMapperOptions options, Type returnType, ConstructorInfo constructor, IEmitReader[] readers)
    : ConstructorActivator(returnType, constructor)
    , IComplexPreview
{
    #region 配置
    /// <summary>
    /// Emit配置
    /// </summary>
    private readonly IMapperOptions _options = options;
    private readonly IEmitReader[] _readers = readers;
    /// <summary>
    /// Emit配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    /// <summary>
    /// 参数读取器
    /// </summary>
    public IEmitReader[] Readers
        => _readers;
    #endregion
    /// <inheritdoc />
    public void Preview(IComplexBundle parent)
    {
        foreach (var reader in _readers)
            parent.Visit(reader);
    }
    //private void Preview(IComplexBundle parent, IEmitReader reader)
    //{
    //    if(reader is ConvertValueReader valueReader)
    //        parent.Visit(valueReader);
    //}
    /// <inheritdoc />
    public override Expression New(IBuildContext context, IEmitBuilder builder, Expression argument)
        => Expression.New(_constructor, GetParameters(context, builder, _readers, argument));
    /// <summary>
    /// 获取参数
    /// </summary>
    /// <param name="context"></param>
    /// <param name="builder"></param>
    /// <param name="readers"></param>
    /// <param name="source"></param>
    /// <returns></returns>
    private static Expression[]? GetParameters(IBuildContext context, IEmitBuilder builder, IEmitReader[] readers, Expression source)
    {
        var count = readers.Length;
        var list = new Expression[count];
        for (int i = 0; i < count; i++)
        {
            var reader = readers[i];
            var item = context.Read(builder, reader, source);
            if (item is null)
                return null;
            list[i] = item;
        }
        return list;
    }
    /// <summary>
    /// 构建含参构造函数激活器
    /// </summary>
    /// <param name="options"></param>
    /// <param name="sourceType"></param>
    /// <param name="destType"></param>
    /// <param name="constructor"></param>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public static ParameterConstructorActivator? Create(IMapperOptions options, Type sourceType, Type destType, ConstructorInfo constructor, ParameterInfo[] parameters)
    {
        IEmitReader[] emitReaders = new IEmitReader[parameters.Length];
        var match = options.GetMemberMatch(sourceType, destType);
        var compare = CompareConverter.ToComparer(match.Comparison);
        var members = ToMembers(constructor, parameters);
        var sourceMembers = match.RecognizeSource(options.MemberCacher.Get(sourceType)?.EmitReaders ?? new Dictionary<string, IEmitMemberReader>());
        var destMembers = match.RecognizeDest(members.ToDictionary(member => member.Name, compare));

        var i = 0;
        foreach (var member in members)
        {
            var readers = match.SelectReader(sourceMembers, destMembers, member);
            var reader = GetReader(options, member, readers)
                ?? CheckDefaultValue(options, member);
            // 缺少参数匹配或默认值无法调用构造函数
            if (reader is null)
                return null;
            emitReaders[i++] = reader;
        }
        return new ParameterConstructorActivator(options, destType, constructor, emitReaders);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="constructor"></param>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public static ConstructorParameterMember[] ToMembers(ConstructorInfo constructor, ParameterInfo[] parameters)
    {
        var members = new ConstructorParameterMember[parameters.Length];
        var i = 0;
        foreach (var parameter in parameters)
        {
            members[i++] = new ConstructorParameterMember(constructor, parameter);
        }
        return members;
    }

    /// <summary>
    /// 检查默认值
    /// </summary>
    /// <param name="options"></param>
    /// <param name="parameterMember"></param>
    /// <returns></returns>
    public static IEmitReader? CheckDefaultValue(IMapperOptions options, ConstructorParameterMember parameterMember)
    {
        var builder = options.DefaultValueProvider.BuildCore(parameterMember);
        if (builder is null)
        {
            var defaultValue = parameterMember.DefaultValue;
            if (defaultValue is null)
                return null;
            return new ConstantReaderWrapper(defaultValue);
        }
        return new BuilderReaderAdapter(builder);
    }
    /// <summary>
    /// 匹配读取器
    /// </summary>
    /// <param name="options"></param>
    /// <param name="parameter"></param>
    /// <param name="readers"></param>
    /// <returns></returns>
    private static IEmitMemberReader? GetReader(IMapperOptions options, ConstructorParameterMember parameter, IEnumerable<IEmitMemberReader> readers)
    {
        var valueType = parameter.ValueType;
        foreach (var reader in readers)
        {
            var emitMemberReader = reader;
            if (options.VerifyValueType(ref emitMemberReader, valueType))
                return emitMemberReader;
        }
        return null;
    }
}
