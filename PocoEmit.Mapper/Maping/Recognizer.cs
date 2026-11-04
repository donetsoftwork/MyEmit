using Hand.Maping;
using System.Collections.Generic;
using System.Linq;

namespace PocoEmit.Maping;

/// <summary>
/// 识别器
/// </summary>
internal class Recognizer(IProjection<string>[] projections)
    : IRecognizer<string>
{
    #region 配置
    private readonly IProjection<string>[] _projections = projections;
    #endregion
    /// <inheritdoc />
    public virtual IDictionary<string, TMember> Recognize<TMember>(IDictionary<string, TMember> members)
    {
        if(_projections.Length == 0)
            return members;
        // 交叉投影(保留所有源规则)
        return _projections.Cross(members);
    }
    /// <inheritdoc />
    public IRecognizer<string> Reverse()
    {

        return new Recognizer([.. _projections.Select(item => item.Reverse())]);
    }
}
