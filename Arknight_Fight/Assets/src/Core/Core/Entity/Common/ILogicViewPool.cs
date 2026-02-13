using UnityEngine;

namespace Core.Entity
{
    /// <summary>
    /// 视图池接口：由上层实现以池化 GameObject/特效。
    /// </summary>
    public interface ILogicViewPool
    {
        GameObject Rent(object viewKey, LogicSpawnParams spawnParams);
        void Return(GameObject view);
    }
}
