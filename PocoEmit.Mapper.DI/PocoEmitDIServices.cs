using Hand.Reflection;
using PocoEmit;
using PocoEmit.Configuration;
using System;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// DI注入扩展方法
/// </summary>
public static class PocoEmitDIServices
{
    #region UseConverter
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection UseConverter(this IServiceCollection services)
    {
        return services.AddSingletonTypedFactory(typeof(IPocoConverter<,>), GetGenericConverter);
    }
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <param name="poco"></param>
    /// <returns></returns>
    public static IServiceCollection UseConverter(this IServiceCollection services, IPoco poco)
    {
        return services.AddSingletonTypedFactory(typeof(IPocoConverter<,>), (sp, converterType) => poco.GetGenericConverter(converterType) ?? throw new InvalidOperationException($"未找到类型{converterType}的转化器"));
    }
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <param name="poco"></param>
    /// <param name="serviceKey"></param>
    /// <returns></returns>
    public static IServiceCollection UseConverter(this IServiceCollection services, IPoco poco, object serviceKey)
    {
        return services.AddKeyedTypedFactorySingleton(typeof(IPocoConverter<,>), serviceKey, (sp, key, converterType) => poco.GetGenericConverter(converterType) ?? throw new InvalidOperationException($"未找到类型{converterType}的转化器"));
    }
    #endregion
    #region UseCopier
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection UseCopier(this IServiceCollection services)
    {
        return services.AddSingletonTypedFactory(typeof(IPocoCopier<,>), GetGenericCopier);
    }
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <param name="mapper"></param>
    /// <returns></returns>
    public static IServiceCollection UseCopier(this IServiceCollection services, IMapperOptions mapper)
    {
        return services.AddSingletonTypedFactory(typeof(IPocoCopier<,>), (sp, copierType) => mapper.GetGenericCopier(copierType) ?? throw new InvalidOperationException($"未找到类型{copierType}的复制器"));
    }
    /// <summary>
    /// 注册转化接口
    /// </summary>
    /// <param name="services"></param>
    /// <param name="mapper"></param>
    /// <param name="serviceKey"></param>
    /// <returns></returns>
    public static IServiceCollection UseCopier(this IServiceCollection services, IMapperOptions mapper, object serviceKey)
    {
        return services.AddKeyedTypedFactorySingleton(typeof(IPocoCopier<,>), serviceKey, (sp, key, copierType) => mapper.GetGenericCopier(copierType) ?? throw new InvalidOperationException($"未找到类型{copierType}的复制器"));
    }
    #endregion
    #region GetGenericConverter
    /// <summary>
    /// 获取类型转化(用于IOC注入)
    /// </summary>
    /// <param name="sp"></param>
    /// <param name="converterType"></param>
    /// <returns></returns>
    private static object GetGenericConverter(IServiceProvider sp, Type converterType)
    {
        IMapper mapper = sp.GetService<IMapper>() ?? Mapper.Default;
        return GetGenericConverter(mapper, converterType) ?? throw new InvalidOperationException($"未找到类型{converterType}的转化器");
    }
    /// <summary>
    /// 获取类型转化(用于IOC注入)
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="converterType"></param>
    /// <returns></returns>
    public static object? GetGenericConverter(this IPoco poco, Type converterType)
    {
        if (!ReflectionType.IsGenericType(converterType, typeof(IPocoConverter<,>)))
            return null;
        var argumentsType = converterType.GetGenericArguments();
        return poco.GetObjectConverter(argumentsType[0], argumentsType[1]);
    }
    #endregion
    #region GetGenericCopier
    /// <summary>
    /// 获取复制器(用于IOC注)
    /// </summary>
    /// <param name="sp"></param>
    /// <param name="converterType"></param>
    /// <returns></returns>
    private static object GetGenericCopier(IServiceProvider sp, Type converterType)
    {
        IMapper mapper = sp.GetService<IMapper>() ?? Mapper.Default;
        return mapper.GetGenericCopier(converterType) ?? throw new InvalidOperationException($"未找到类型{converterType}的复制器");
    }
    /// <summary>
    /// 获取复制器(用于IOC注)
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="copierType"></param>
    /// <returns></returns>
    public static object? GetGenericCopier(this IMapper mapper, Type copierType)
    {
        if (!ReflectionType.IsGenericType(copierType, typeof(IPocoCopier<,>)))
            return null;
        
        var argumentsType = copierType.GetGenericArguments();
        return mapper.GetObjectCopier(argumentsType[0], argumentsType[1]);
    }
    #endregion
}
