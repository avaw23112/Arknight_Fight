using System;
using System.Threading;
using Arch.Tools;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Cysharp.Threading.Tasks;
using Events;
using LayerBase.DI;
using Tools.WorldState;
using UnityEngine.SceneManagement;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Core.Core.Scene
{
    /// <summary>
    /// 管理场景以及处理场景相关的事件
    /// </summary>
    public class SceneManager : IWorldState<SceneState>
    {
        private IService layerContainer;
        
        public static string CurrenSceneName { get ;private set ; }
        
        public SceneManager(IService layerContainer)
        {
            this.layerContainer = layerContainer;
        }
        
        CancellationTokenSource m_loadingCts;
        
        bool m_isLoading;
        string m_currentScene;
        float m_loadingProgress;
        public string CurrentScene => m_currentScene ?? UnitySceneManager.GetActiveScene().name;

        public void ExportState(ref SceneState stateSyncEvent)
        {
            stateSyncEvent.CurrentScene = CurrentScene;
        }

        public void ImportState(in SceneState stateSyncEvent)
        {
            if (string.IsNullOrEmpty(stateSyncEvent.CurrentScene))
            {
                ArchLog.LogWarning("已阻止同步无效场景");
                return;
            }
            if (string.Equals(m_currentScene,stateSyncEvent.CurrentScene))
            {
                ArchLog.LogWarning("已经切换至当前场景");
                return;
            }
            
            //场景切换
            m_currentScene = stateSyncEvent.CurrentScene;
            ChangeScene(m_currentScene).Forget();
        }

        public async UniTask ChangeScene(string newSceneName)
        {
            if (string.IsNullOrWhiteSpace(newSceneName))
            {
                throw new ArgumentException("Scene name cannot be null or empty.", nameof(newSceneName));
            }

            if (m_isLoading)
            {
                throw new InvalidOperationException("Another scene change is already in progress.");
            }

            if (CurrentScene == newSceneName)
            {
                return;
            }

            m_loadingCts = new CancellationTokenSource();
            m_isLoading = true;
            m_loadingProgress = 0f;

            try
            {
                //场景切换开始
                layerContainer.Post(new LocalManagerSceneChangeEvent(){newSceneName = newSceneName});
                
                var asyncOperation = UnitySceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Single);
                if (asyncOperation == null)
                {
                    throw new InvalidOperationException($"LoadSceneAsync returned null for scene '{newSceneName}'.");
                }

                asyncOperation.allowSceneActivation = true;

                // Keep yielding frames until the scene finishes loading.
                while (!asyncOperation.isDone)
                {
                    layerContainer.Post(new LocalManagerSceneChangingEvent(){progress = m_loadingProgress,isLoading = true});
                    
                    m_loadingProgress = asyncOperation.progress;
                    m_loadingCts.Token.ThrowIfCancellationRequested();
                    await UniTask.Yield(m_loadingCts.Token);
                }
                
                m_loadingProgress = 1f;
                m_currentScene = newSceneName;
                CurrenSceneName = newSceneName;
                
                layerContainer.Post(new LocalManagerSceneChangedEvent());
            }
            finally
            {
                m_isLoading = false;
                m_loadingCts?.Dispose();
                m_loadingCts = null;
            }
        }
    }
}
