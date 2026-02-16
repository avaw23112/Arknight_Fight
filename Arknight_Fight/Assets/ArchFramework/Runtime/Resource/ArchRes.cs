using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Arch.Resource
{
	public static class ArchRes
	{
		private static IResProvider _provider;

		public static void SetProvider(IResProvider provider)
		{
			_provider = provider ?? throw new ArgumentNullException(nameof(provider));
		}

		public static UniTask InitializeAsync()
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.InitializeAsync();
		}

		public static UniTask<T> LoadAsync<T>(string name) where T : class
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.LoadAsync<T>(name);
		}
		
		public static T Load<T>(string name) where T : class
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.Load<T>(name);
		}

		public static async UniTask<T> LoadAsync<T>(string label, string name) where T : class
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return await _provider.LoadAsync<T>(label, name);
		}

		public static UniTask<IEnumerable<T>> LoadAllByLabelAsync<T>(string label) where T : class
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.LoadAllByLabelAsync<T>(label);
		}

		public static IEnumerable<T> LoadAllByLabel<T>(string label) where T : class
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.LoadAllByLabel<T>(label);
		}

		public static void Release(string name)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider?.Release(name);
		}
			

		public static void Release(string label, string name)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider.Release(label, name);
		}

		public static void ForceRelease(string name)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider.ForceRelease(name);
		}

		public static void ForceRelease(string label, string name)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider.ForceRelease(label, name);
		}

		public static void ForceReleaseLabel(string label)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider.ForceReleaseLabel(label);
		}

		public static UniTask<UnityEngine.GameObject> InstantiateAsync(string name, UnityEngine.Transform parent = null)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.InstantiateAsync(name, parent);
		}

		public static UniTask<UnityEngine.GameObject> InstantiateAsync(string label, string name, UnityEngine.Transform parent = null)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			return _provider.InstantiateAsync(label, name, parent);
		}
		public static void DestroyInstance(UnityEngine.Object instance)
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider.DestroyInstance(instance);
		}

		public static void ReleaseAll()
		{
			if (_provider == null) throw new InvalidOperationException("Provider not set.");
			_provider?.ReleaseAll();	
		}
	}
}