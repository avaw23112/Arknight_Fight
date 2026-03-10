using Arch;
using Core.Core.Attack;

namespace Core.Net.Component
{
    /// <summary>
    /// 实体网络句柄组件。
    /// 统一将 NetEntityToken 挂载到实体本体，便于直接读取网络标识。
    /// </summary>
    public struct NetEntityTokenComponent : IComponent
    {
        public NetEntityToken Token;
    }
}
