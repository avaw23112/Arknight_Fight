using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"ArchFramework.Runtime.dll",
		"Code.Shared.dll",
		"LayerBase.Task.dll",
		"LayerBase.dll",
		"System.Core.dll",
		"System.dll",
		"UniTask.dll",
		"UnityEngine.CoreModule.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// Core.Core.Collector.TypeCollector.ObjectPool.<>c__DisplayClass2_0<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool.<>c__DisplayClass2_0<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Core.Core.Collector.TypeCollector<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,object>>
	// Cysharp.Threading.Tasks.IUniTaskSource<object>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,object>>
	// Cysharp.Threading.Tasks.UniTask.Awaiter<object>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,object>>
	// Cysharp.Threading.Tasks.UniTask.IsCanceledSource<object>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,object>>
	// Cysharp.Threading.Tasks.UniTask.MemoizeSource<object>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,object>>
	// Cysharp.Threading.Tasks.UniTask<object>
	// Events.Event<Events.GameStartEvent>
	// Events.Event<Test.AfterGameStart>
	// LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegateAsync<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.EventHandleDelegateAsync<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.IEventHandler<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.IEventHandler<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.IEventHandlerAsync<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.IEventHandlerAsync<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventStateTrace.FreeList<LayerBase.Core.EventStateTrace.EventState>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// LayerBase.Core.UnmanagedList.UnmanagedList<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.UnmanagedList.UnmanagedList<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.UnmanagedList.UnmanagedList<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.UnmanagedList.UnmanagedList<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Event.EventMetaData.EventMetaData<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Event.EventMetaData.EventMetaData<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Event.EventMetaData.EventMetaData<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Event.EventMetaData.EventMetaData<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Layers.Layer.<>c__42<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Layers.Layer.<>c__42<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyQueue.<>c__DisplayClass8_0<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyQueue.<>c__DisplayClass8_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyQueue<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.TimerScheduler.<>c__DisplayClass49_0<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.TimerScheduler.<>c__DisplayClass49_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// System.Action<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Action<Events.GameStartEvent>
	// System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Action<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Action<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Action<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Action<Test.AfterGameStart>
	// System.Action<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Action<UnityEngine.Vector2>
	// System.Action<UnityEngine.Vector3>
	// System.Action<object,LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Action<object,LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Action<object,object>
	// System.Action<object>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Collections.Generic.ArraySortHelper<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ArraySortHelper<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
	// System.Collections.Generic.ArraySortHelper<object>
	// System.Collections.Generic.Comparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Comparer<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.Comparer<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.Comparer<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Collections.Generic.Comparer<System.ValueTuple<byte,object>>
	// System.Collections.Generic.Comparer<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.Comparer<UnityEngine.Vector2>
	// System.Collections.Generic.Comparer<UnityEngine.Vector3>
	// System.Collections.Generic.Comparer<byte>
	// System.Collections.Generic.Comparer<int>
	// System.Collections.Generic.Comparer<object>
	// System.Collections.Generic.Comparer<ushort>
	// System.Collections.Generic.Dictionary.Enumerator<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary.KeyCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.KeyCollection<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.KeyCollection<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary.ValueCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.ValueCollection<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.ValueCollection<object,object>
	// System.Collections.Generic.Dictionary<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.Dictionary<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary<int,object>
	// System.Collections.Generic.Dictionary<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.EqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.EqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.EqualityComparer<LayerBase.Core.EventCatalogue.EventCategoryToken>
	// System.Collections.Generic.EqualityComparer<LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,object>>
	// System.Collections.Generic.EqualityComparer<byte>
	// System.Collections.Generic.EqualityComparer<int>
	// System.Collections.Generic.EqualityComparer<object>
	// System.Collections.Generic.EqualityComparer<ushort>
	// System.Collections.Generic.HashSet.Enumerator<object>
	// System.Collections.Generic.HashSet<object>
	// System.Collections.Generic.ICollection<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ICollection<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.ICollection<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ICollection<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ICollection<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.ICollection<UnityEngine.Vector2>
	// System.Collections.Generic.ICollection<UnityEngine.Vector3>
	// System.Collections.Generic.ICollection<object>
	// System.Collections.Generic.IComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IComparer<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IComparer<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IComparer<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IComparer<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IComparer<UnityEngine.Vector2>
	// System.Collections.Generic.IComparer<UnityEngine.Vector3>
	// System.Collections.Generic.IComparer<object>
	// System.Collections.Generic.IEnumerable<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEnumerable<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IEnumerable<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerable<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerable<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerable<object>
	// System.Collections.Generic.IEnumerator<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEnumerator<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IEnumerator<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerator<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerator<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerator<object>
	// System.Collections.Generic.IEqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.IEqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEqualityComparer<LayerBase.Core.EventCatalogue.EventCategoryToken>
	// System.Collections.Generic.IEqualityComparer<int>
	// System.Collections.Generic.IEqualityComparer<object>
	// System.Collections.Generic.IList<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IList<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IList<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IList<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IList<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IList<UnityEngine.Vector2>
	// System.Collections.Generic.IList<UnityEngine.Vector3>
	// System.Collections.Generic.IList<object>
	// System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.KeyValuePair<int,object>
	// System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.List.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.List.Enumerator<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.List.Enumerator<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.List.Enumerator<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.List.Enumerator<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector2>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.List<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.List<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.List<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.List<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.List<UnityEngine.Vector2>
	// System.Collections.Generic.List<UnityEngine.Vector3>
	// System.Collections.Generic.List<object>
	// System.Collections.Generic.ObjectComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ObjectComparer<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.ObjectComparer<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ObjectComparer<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,object>>
	// System.Collections.Generic.ObjectComparer<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector2>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectComparer<byte>
	// System.Collections.Generic.ObjectComparer<int>
	// System.Collections.Generic.ObjectComparer<object>
	// System.Collections.Generic.ObjectComparer<ushort>
	// System.Collections.Generic.ObjectEqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.ObjectEqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ObjectEqualityComparer<LayerBase.Core.EventCatalogue.EventCategoryToken>
	// System.Collections.Generic.ObjectEqualityComparer<LayerBase.Core.EventStateTrace.EventGlobalInfo>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,object>>
	// System.Collections.Generic.ObjectEqualityComparer<byte>
	// System.Collections.Generic.ObjectEqualityComparer<int>
	// System.Collections.Generic.ObjectEqualityComparer<object>
	// System.Collections.Generic.ObjectEqualityComparer<ushort>
	// System.Collections.Generic.SortedList.Enumerator<object,object>
	// System.Collections.Generic.SortedList.KeyList<object,object>
	// System.Collections.Generic.SortedList.SortedListKeyEnumerator<object,object>
	// System.Collections.Generic.SortedList.SortedListValueEnumerator<object,object>
	// System.Collections.Generic.SortedList.ValueList<object,object>
	// System.Collections.Generic.SortedList<object,object>
	// System.Collections.Generic.Stack.Enumerator<int>
	// System.Collections.Generic.Stack.Enumerator<object>
	// System.Collections.Generic.Stack<int>
	// System.Collections.Generic.Stack<object>
	// System.Collections.ObjectModel.ReadOnlyCollection<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.ObjectModel.ReadOnlyCollection<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.ObjectModel.ReadOnlyCollection<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.ObjectModel.ReadOnlyCollection<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.ObjectModel.ReadOnlyCollection<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector2>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3>
	// System.Collections.ObjectModel.ReadOnlyCollection<object>
	// System.Comparison<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Comparison<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Comparison<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Comparison<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Comparison<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Comparison<UnityEngine.Vector2>
	// System.Comparison<UnityEngine.Vector3>
	// System.Comparison<object>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Func<System.ValueTuple<byte,object>>
	// System.Func<object,LayerBase.Tools.Timer.TimerToken>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Func<object,System.ValueTuple<byte,object>>
	// System.Func<object,byte>
	// System.Func<object,object,object>
	// System.Func<object,object>
	// System.Func<object>
	// System.Func<ulong,Core.Core.Collector.CharacterToken>
	// System.Func<ulong,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Predicate<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Predicate<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Predicate<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Predicate<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Predicate<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Predicate<UnityEngine.Vector2>
	// System.Predicate<UnityEngine.Vector3>
	// System.Predicate<object>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<object>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter<object>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<object>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.TaskAwaiter<object>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,object>>
	// System.Runtime.CompilerServices.ValueTaskAwaiter<object>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<object>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.Sources.IValueTaskSource<object>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.Task<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.Task<object>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<object>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.TaskFactory<object>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask.<>c<object>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.ValueTask.ValueTaskSourceAsTask<object>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Threading.Tasks.ValueTask<System.ValueTuple<byte,object>>
	// System.Threading.Tasks.ValueTask<object>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.ValueTuple<byte,System.ValueTuple<byte,object>>
	// System.ValueTuple<byte,object>
	// System.ValueTuple<int,ushort>
	// }}

	public void RefMethods()
	{
		// object Arch.Resource.ArchRes.Instantiate<object>(string,UnityEngine.Transform)
		// Cysharp.Threading.Tasks.UniTask<object> Arch.Resource.ArchRes.InstantiateAsync<object>(string,UnityEngine.Transform)
		// object Arch.Resource.IResProvider.Instantiate<object>(string,UnityEngine.Transform)
		// Cysharp.Threading.Tasks.UniTask<object> Arch.Resource.IResProvider.InstantiateAsync<object>(string,UnityEngine.Transform)
		// Core.Core.Collector.CharacterToken Core.Core.Collector.CharacterCollector.GetToken<object>()
		// Core.Core.Collector.CharacterToken Core.Core.Collector.TypeCollector<Core.Core.Collector.CharacterToken,object>.GetToken<object>()
		// Core.Core.StatModifier.Equip.Collector.EquipToken Core.Core.Collector.TypeCollector<Core.Core.StatModifier.Equip.Collector.EquipToken,object>.GetToken<object>()
		// Core.Core.StatModifier.Equip.Collector.EquipToken Core.Core.StatModifier.Equip.Collector.EquipCollector.GetToken<object>()
		// object Core.Interactive.UI.Tools.UITools.UITool.FindComponentInChild<object>(UnityEngine.GameObject,string,bool,System.StringComparison)
		// System.Void Events.HU_EVENTBUS.Publish<Test.AfterGameStart>(Test.AfterGameStart&)
		// System.Void LayerBase.Async.LBTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__1>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__1&)
		// System.Void LayerBase.Async.LBTaskMethodBuilder.Start<Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__1>(Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__1&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.HandleOrdered<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&,int)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.HandleOrdered<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&,int)
		// System.Void LayerBase.Core.Event.EventDispatcher.HandleUnordered<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&,int)
		// System.Void LayerBase.Core.Event.EventDispatcher.HandleUnordered<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&,int)
		// System.Void LayerBase.Core.Event.EventDispatcher.Subscribe<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>(LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>)
		// int LayerBase.Core.EventStateTrace.EventCounter.Increment<Core.Core.Event.LocalCommend_CreateCharacter>()
		// int LayerBase.Core.EventStateTrace.EventCounter.Increment<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// int LayerBase.Core.EventStateTrace.EventCounter.Increment<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>()
		// int LayerBase.Core.EventStateTrace.EventCounter.Increment<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>()
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>&)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// object LayerBase.DI.ServiceProvider.Get<object>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>()
		// System.Void LayerBase.Event.EventMetaData.EventMetaDataHandler.OnEventExpectation<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter,System.Exception)
		// System.Void LayerBase.Event.EventMetaData.EventMetaDataHandler.OnEventExpectation<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent,System.Exception)
		// System.Void LayerBase.Event.EventMetaData.IEventMetaData.OnEventExpectation<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter,System.Exception)
		// System.Void LayerBase.Event.EventMetaData.IEventMetaData.OnEventExpectation<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent,System.Exception)
		// LayerBase.Layers.Layer LayerBase.LayerHub.LayerHub.ResolveInstance<object>()
		// System.Void LayerBase.Layers.Layer.<Drop>b__38_0<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Layers.Layer.<Drop>b__38_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// LayerBase.Layers.Layer LayerBase.Layers.Layer.<DropInternal>b__42_0<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Layers.Layer LayerBase.Layers.Layer.<DropInternal>b__42_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// System.Void LayerBase.Layers.Layer.<DropInternal>b__42_1<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Layers.Layer.<DropInternal>b__42_1<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// LayerBase.Core.Event.EventHandledState LayerBase.Layers.Layer.Dispatch<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Layers.Layer.Dispatch<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// System.Void LayerBase.Layers.Layer.Drop<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter&)
		// System.Void LayerBase.Layers.Layer.Drop<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent&)
		// System.Void LayerBase.Layers.Layer.DropInternal<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.DropInternal<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Layers.LayerMetaData.LayerDispatchStrategy LayerBase.Layers.Layer.GetLayerStrategy<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// LayerBase.Layers.LayerMetaData.LayerDispatchStrategy LayerBase.Layers.Layer.GetLayerStrategy<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// object LayerBase.Layers.Layer.GetService<object>()
		// System.Void LayerBase.Layers.Layer.PostDrop<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.PostDrop<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// System.Void LayerBase.Layers.Layer.ProcessEventDirectionally<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&,System.Func<LayerBase.Layers.Layer>,System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>,System.Action<LayerBase.Layers.Layer,LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// System.Void LayerBase.Layers.Layer.ProcessEventDirectionally<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&,System.Func<LayerBase.Layers.Layer>,System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>,System.Action<LayerBase.Layers.Layer,LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// System.Void LayerBase.Layers.Layer.Subscribe<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>(LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>&)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>&)
		// bool LayerBase.Layers.Layer.UsedLayerStrategy<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>,System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// bool LayerBase.Layers.Layer.UsedLayerStrategy<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>,System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// System.Void LayerBase.Tools.Timer.TimerScheduler.FireOnFrequency<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter&,System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// System.Void LayerBase.Tools.Timer.TimerScheduler.FireOnFrequency<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent&,System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// LayerBase.Tools.Timer.FrequencyQueue<Core.Core.Event.LocalCommend_CreateCharacter> LayerBase.Tools.Timer.TimerScheduler.GetFrequencyQueue<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Tools.Timer.FrequencyQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent> LayerBase.Tools.Timer.TimerScheduler.GetFrequencyQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// LayerBase.Tools.Timer.TimerToken LayerBase.Tools.Timer.TimerScheduler.RegisterFrequencyInternal<Core.Core.Event.LocalCommend_CreateCharacter>(System.Func<LayerBase.Tools.Timer.FrequencyQueue<Core.Core.Event.LocalCommend_CreateCharacter>,LayerBase.Tools.Timer.TimerToken>)
		// LayerBase.Tools.Timer.TimerToken LayerBase.Tools.Timer.TimerScheduler.RegisterFrequencyInternal<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(System.Func<LayerBase.Tools.Timer.FrequencyQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>,LayerBase.Tools.Timer.TimerToken>)
		// LayerBase.Tools.Timer.TimerToken LayerBase.Tools.Timer.TimerScheduler.RegisterOnFrequency<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter&,System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// LayerBase.Tools.Timer.TimerToken LayerBase.Tools.Timer.TimerScheduler.RegisterOnFrequency<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent&,System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.GameObject.AddComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
	}
}