using AutoMapper;
using AutoMapper.Internal;
using BenchmarkDotNet.Attributes;
using MapperBench.Supports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PocoEmit;
using PocoEmit.Configuration;
using PocoEmit.Resolves;
using System.Linq.Expressions;

namespace MapperBench;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 5000000)]
public class NodeBench
{
    #region 配置
    private static Node _node = Node.GetNode();
    private AutoMapper.IMapper _auto;
    private Func<Node, NodeDTO, ResolutionContext, NodeDTO> _autoFunc;
    private ResolutionContext _resolutionContext;
    private PocoEmit.IMapper _pocoContext;
    private PocoEmit.IMapper _poco;
    private Func<Node, NodeDTO> _pocoCircleFunc;
    private Func<IConvertContext, Node, NodeDTO> _pocoContextFunc;
    #endregion

    [Benchmark]
    public NodeDTO Auto()
    {
        return _auto.Map<Node, NodeDTO>(_node);
    }
    [Benchmark]
    public NodeDTO AutoFunc()
    {
        return _autoFunc(_node, default(NodeDTO), _resolutionContext);
    }
    [Benchmark(Baseline = true)]
    public NodeDTO Poco()
    {
        return _poco.Convert<Node, NodeDTO>(_node);
    }
    [Benchmark]
    public NodeDTO PocoFunc()
    {
        return _pocoCircleFunc(_node);
    }
    [Benchmark]
    public NodeDTO PocoContextFunc()
    {
        using var context = SingleContext<Node, NodeDTO>.Pool.Get();
        return _pocoContextFunc(context, _node);
    }

    [GlobalSetup]
    public void Setup()
    {
        _auto = ConfigureAutoMapper();
        {
            var configuration = _auto.ConfigurationProvider.Internal();
            var mapRequest = new MapRequest(new TypePair(typeof(Node), typeof(NodeDTO)));
            _autoFunc = configuration.GetExecutionPlan<Node, NodeDTO>(mapRequest);
        }
        {
            var field = typeof(AutoMapper.Mapper).GetField("_defaultContext", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            _resolutionContext = (ResolutionContext)field!.GetValue(_auto)!;
        }
        _pocoContext = PocoEmit.Mapper.Default;
        _poco = PocoEmit.Mapper.Create(new MapperOptions { Cached = ComplexCached.Circle });
        _pocoCircleFunc = _poco.GetConvertFunc<Node, NodeDTO>()!;
        _pocoContextFunc = _pocoContext.GetContextConvertFunc<Node, NodeDTO>()!;
    }
    private static AutoMapper.IMapper ConfigureAutoMapper()
    {
        var provider = new ServiceCollection()
            .AddLogging()
            .AddAutoMapper(CreateMap)
            .BuildServiceProvider();
        return provider.GetRequiredService<AutoMapper.IMapper>();
        //return new MapperConfiguration(CreateMap, LoggerFactory.Create(_ => { }));
    }
    private static void CreateMap(IMapperConfigurationExpression cfg)
    {
        cfg.CreateMap<Node, NodeDTO>();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public NodeDTO BuildAuto()
    {
        LambdaExpression expression = _auto.ConfigurationProvider.BuildExecutionPlan(typeof(Node), typeof(NodeDTO));
        string code = FastExpressionCompiler.ToCSharpPrinter.ToCSharpString(expression);
        Console.WriteLine(code);
        return Auto();
    }
    public NodeDTO BuildPoco()
    {
        LambdaExpression expression = _pocoContext.BuildConverter<Node, NodeDTO>();
        string code = FastExpressionCompiler.ToCSharpPrinter.ToCSharpString(expression);
        Console.WriteLine(code);
        return Poco();
    }
}
