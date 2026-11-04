using PocoEmit.Collections;
using PocoEmit.Configuration;
using System.Linq.Expressions;
using System.Reflection;

namespace PocoEmit.Members;

/// <summary>
/// 方法信息
/// </summary>
/// <param name="options"></param>
/// <param name="method"></param>
/// <param name="parameters"></param>
/// <param name="dictionary"></param>
public class MethodBundle<TMethod>(IMapperOptions options, TMethod method, ParameterInfo[] parameters, IDictionary<string, ParameterInfo> dictionary)
    : MemberCollection<ParameterInfo>(dictionary)
    where TMethod : MethodBase
{
    /// <summary>
    /// 方法信息
    /// </summary>
    /// <param name="options"></param>
    /// <param name="method"></param>
    /// <param name="parameters"></param>
    public MethodBundle(IMapperOptions options, TMethod method, ParameterInfo[] parameters)
        : this(options, method, parameters, parameters.ToDictionary(p => p.Name!, StringComparer.OrdinalIgnoreCase))
    {
    }
    /// <summary>
    /// 方法信息
    /// </summary>
    /// <param name="options"></param>
    /// <param name="method"></param>
    public MethodBundle(IMapperOptions options, TMethod method)
        : this(options, method, method.GetParameters())
    {
    }

    #region 配置
    /// <summary>
    /// Emit配置
    /// </summary>
    protected readonly IMapperOptions _options = options;
    /// <summary>
    /// 方法
    /// </summary>
    protected readonly TMethod _method = method;
    /// <summary>
    /// 参数
    /// </summary>
    protected readonly ParameterInfo[] _parameters = parameters;

    /// <summary>
    /// 方法
    /// </summary>
    public TMethod Method
        => _method;
    /// <summary>
    /// Emit配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    #endregion
    /// <summary>
    /// 获取参数读取器
    /// </summary>
    /// <param name="sourceType"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public IEmitReader[] GetArguments(Type sourceType, Type destType)
    {
        var count = _parameters.Length;
        var emitReaders = new IEmitReader[count];
        var match = _options.GetMemberMatch(sourceType, destType);
        var sourceMembers = match.RecognizeSource(_options.MemberCacher.Get(sourceType)?.EmitReaders ?? new Dictionary<string, IEmitMemberReader>());
        var destMembers = match.RecognizeDest(_members);
        for (var i = 0; i < count; i++)
        {
            var parameter = _parameters[i];
            var parameterType = parameter.ParameterType;
            var readers = match.SelectReader(sourceMembers, destMembers, parameter);
            var reader = GetReader(_options, parameterType, readers)
                ?? CheckDefaultValue(_options, parameterType);
            // 缺少参数匹配或默认值无法调用构造函数
            if (reader is null)
            {
                if (parameter.IsOptional)
                    reader = new ConstantReaderWrapper(Expression.Constant(null));
                else
                    throw new InvalidOperationException($"'{parameter.Name}' of type '{parameterType.FullName}' in method '{_method.Name}' cannot be matched or have a default value.");
            }

            emitReaders[i] = reader;
        }
        return emitReaders;
    }
    /// <summary>
    /// 获取读取器
    /// </summary>
    /// <param name="options"></param>
    /// <param name="parameterType"></param>
    /// <param name="readers"></param>
    /// <returns></returns>
    private static IEmitMemberReader? GetReader(IMapperOptions options, Type parameterType, IEnumerable<IEmitMemberReader> readers)
    {
        IEmitMemberReader? emitMemberReader = null;
        foreach (var reader in readers)
        {
            emitMemberReader = reader;
            //options.CheckValueType(ref emitMemberReader, parameterType);
            if (options.VerifyValueType(ref emitMemberReader, parameterType))
                return emitMemberReader;
        }
        return null;
    }
    /// <summary>
    /// 检查默认值
    /// </summary>
    /// <param name="options"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    public static IEmitReader? CheckDefaultValue(IMapperOptions options, Type parameterType)
    {
        var builder = options.DefaultValueProvider.BuildCore(parameterType);
        if (builder is null)
            return null;
        return new BuilderReaderAdapter(builder);
    }
}
