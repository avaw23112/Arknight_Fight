using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Arch.Resource
{
	public interface IResProvider
	{
		UniTask<T> LoadAsync<T>(string name) where T : class;

		public UniTask<T> LoadAsync<T>(string label, string name) where T : class;
		
		T Load<T>(string name) where T : class;

		UniTask InitializeAsync();

		UniTask<IEnumerable<T>> LoadAllByLabelAsync<T>(string label) where T : class;

		void Release(string name);
		public void Release(string label, string name);
		void ReleaseAll();
		public void ForceRelease(string                                name);
		public void ForceRelease(string                                label, string name);
		public void ForceReleaseLabel(string                           label);
		public UniTask<UnityEngine.GameObject> InstantiateAsync(string name, UnityEngine.Transform parent = null);
		IEnumerable<T> LoadAllByLabel<T>(string                        aotLabel) where T : class;

		public UniTask<UnityEngine.GameObject> InstantiateAsync(string label, string name, UnityEngine.Transform parent = null);

		public void DestroyInstance(UnityEngine.Object instance);
	}
}