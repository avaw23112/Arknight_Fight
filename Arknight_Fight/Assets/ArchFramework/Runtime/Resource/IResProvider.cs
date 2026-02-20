using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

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
		public void ForceRelease(string              name);
		public void ForceRelease(string              label, string name);
		public void ForceReleaseLabel(string         label);
		IEnumerable<T> LoadAllByLabel<T>(string      aotLabel) where T : class;
		public UniTask<T> InstantiateAsync<T>(string name,  UnityEngine.Transform parent = null)where T : Object;
		public UniTask<T> InstantiateAsync<T>(string label, string name, UnityEngine.Transform parent = null)where T : Object;
		public T Instantiate<T>(string name,  UnityEngine.Transform parent = null)where T : Object;

		public void DestroyInstance(UnityEngine.Object instance);
	}
}