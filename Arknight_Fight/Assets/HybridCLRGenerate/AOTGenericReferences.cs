using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"Arch.LowLevel.dll",
		"Arch.dll",
		"ArchFramework.Runtime.dll",
		"Code.Shared.dll",
		"CommunityToolkit.HighPerformance.dll",
		"LayerBase.Task.dll",
		"LayerBase.dll",
		"System.Core.dll",
		"System.Runtime.CompilerServices.Unsafe.dll",
		"System.dll",
		"UniTask.dll",
		"UnityEngine.CoreModule.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// Arch.Core.Events.ComponentSetHandler<Core.Entity.ViewComponent>
	// Arch.Core.Events.Events<Core.Entity.ViewComponent>
	// Arch.LowLevel.Array<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
	// Arch.LowLevel.Enumerator<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
	// Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>
	// Arch.LowLevel.Jagged.JaggedArray<Arch.Core.EntityData>
	// Core.Core.Collector.TypeCollector.ObjectPool.<>c__DisplayClass2_0<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool.<>c__DisplayClass2_0<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool.<>c__DisplayClass2_0<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Core.Core.Collector.TypeCollector.ObjectPool<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// Core.Core.Collector.TypeCollector<Core.Core.Collector.CharacterToken,object>
	// Core.Core.Collector.TypeCollector<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// Core.Core.Collector.TypeCollector<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// Core.Core.StatModifier.Context.Context<Core.Core.Context.BaseAttackState>
	// Core.Core.StatModifier.Context.Context<Core.Core.Context.BaseDodgeState>
	// Core.Core.StatModifier.Context.Context<Core.Core.Context.BaseMovementState>
	// Core.Core.StatModifier.Modifier.IStatModifier<Core.Core.Context.BaseAttackState>
	// Core.Core.StatModifier.Modifier.IStatModifier<Core.Core.Context.BaseDodgeState>
	// Core.Core.StatModifier.Modifier.IStatModifier<Core.Core.Context.BaseMovementState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets.<>c__DisplayClass5_0<Core.Core.Context.BaseAttackState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets.<>c__DisplayClass5_0<Core.Core.Context.BaseDodgeState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets.<>c__DisplayClass5_0<Core.Core.Context.BaseMovementState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets<Core.Core.Context.BaseAttackState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets<Core.Core.Context.BaseDodgeState>
	// Core.Core.StatModifier.Modifier.ModifierBuckets<Core.Core.Context.BaseMovementState>
	// Core.Core.StateMachine.StateMachineShell.StateMachineHook.Hook<float,float>
	// Core.Core.StateMachine.StateMachineShell.StateMachineHook<float,float>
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
	// LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>
	// LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.Event.EventDispatcher.<>c__27<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_0<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_0<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_1<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_1<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_1<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_2<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_2<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket.<>c__DisplayClass17_2<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.OrderedHandlerEntry<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.OrderedHandlerEntry<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.OrderedHandlerEntry<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelHandlerEntry<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.ParallelHandlerEntry<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelHandlerEntry<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue.<>c<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue.<>c<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue.<>c<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.ParallelSubscriptionQueue<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.Event.EventDispatcher.UnorderedHandlerEntry<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.Event.EventDispatcher.UnorderedHandlerEntry<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.Event.EventDispatcher.UnorderedHandlerEntry<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegateAsync<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.EventHandleDelegateAsync<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.EventHandleDelegateAsync<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventHandler.IEventHandler<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.IEventHandler<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.IEventHandler<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventHandler.IEventHandlerAsync<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.EventHandler.IEventHandlerAsync<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.EventHandler.IEventHandlerAsync<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>
	// LayerBase.Core.EventStateTrace.FreeList<LayerBase.Core.EventStateTrace.EventState>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue.Segment<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// LayerBase.Core.PooledChunkedOverwriteQueue<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// LayerBase.Core.UnmanagedList.UnmanagedList<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Core.UnmanagedList.UnmanagedList<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>
	// LayerBase.Core.UnmanagedList.UnmanagedList<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Core.UnmanagedList.UnmanagedList<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Core.UnmanagedList.UnmanagedList<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerAttack1Event>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerChargeAttack1Event>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerCrouchEvent>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerDodgeEvent>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerJumpEvent>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerLookEvent>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerMoveEvent>
	// LayerBase.Event.Delay.IDelayPublisher<Core.InputSystem.CharacterControlEvent.LocalPlayerPrepareAttack1Event>
	// LayerBase.Event.EventMetaData.EventMetaData<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Event.EventMetaData.EventMetaData<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>
	// LayerBase.Event.EventMetaData.EventMetaData<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Event.EventMetaData.EventMetaData<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// LayerBase.Event.EventMetaData.EventMetaData<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// LayerBase.Layers.Layer.<>c__47<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Layers.Layer.<>c__47<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyQueue.<>c__DisplayClass8_0<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyQueue.<>c__DisplayClass8_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyQueue<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyQueue<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// LayerBase.Tools.Timer.TimerScheduler.<>c__DisplayClass49_0<Core.Core.Event.LocalCommend_CreateCharacter>
	// LayerBase.Tools.Timer.TimerScheduler.<>c__DisplayClass49_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>
	// RefEvent.RefAction<Core.Entity.ViewComponent>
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
	// System.Action<int>
	// System.Action<object,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo>
	// System.Action<object,LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Action<object,LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Action<object,object,object>
	// System.Action<object,object>
	// System.Action<object>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.ArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.LockedStack<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool.PerCoreLockedStacks<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>>
	// System.Buffers.TlsOverPerCoreLockedStacksArrayPool<LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>>
	// System.ByReference<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
	// System.Collections.Concurrent.ConcurrentDictionary.<GetEnumerator>d__35<int,object>
	// System.Collections.Concurrent.ConcurrentDictionary.DictionaryEnumerator<int,object>
	// System.Collections.Concurrent.ConcurrentDictionary.Node<int,object>
	// System.Collections.Concurrent.ConcurrentDictionary.Tables<int,object>
	// System.Collections.Concurrent.ConcurrentDictionary<int,object>
	// System.Collections.Concurrent.ConcurrentQueue.<Enumerate>d__28<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Concurrent.ConcurrentQueue.<Enumerate>d__28<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Concurrent.ConcurrentQueue.<Enumerate>d__28<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Concurrent.ConcurrentQueue.Segment<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Concurrent.ConcurrentQueue.Segment<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Concurrent.ConcurrentQueue.Segment<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Concurrent.ConcurrentQueue<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Concurrent.ConcurrentQueue<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Concurrent.ConcurrentQueue<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Generic.ArraySortHelper<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ArraySortHelper<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ArraySortHelper<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
	// System.Collections.Generic.ArraySortHelper<int>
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
	// System.Collections.Generic.Dictionary.Enumerator<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.Enumerator<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary.KeyCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.KeyCollection<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary.KeyCollection<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary.ValueCollection<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary.ValueCollection<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary.ValueCollection<object,object>
	// System.Collections.Generic.Dictionary<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.Dictionary<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.Dictionary<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.Dictionary<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.Dictionary<int,object>
	// System.Collections.Generic.Dictionary<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.Dictionary<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.Dictionary<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.EqualityComparer<Arch.Core.EntityData>
	// System.Collections.Generic.EqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.EqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.EqualityComparer<Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.EqualityComparer<LayerBase.Core.EventCatalogue.EventCategoryToken>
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
	// System.Collections.Generic.ICollection<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ICollection<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ICollection<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Generic.ICollection<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.ICollection<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.ICollection<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Core.Core.StateMachine.Collector.StateMachineToken,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Core.Core.StateMachine.Collector.StateMachineToken>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ICollection<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.ICollection<UnityEngine.Vector2>
	// System.Collections.Generic.ICollection<UnityEngine.Vector3>
	// System.Collections.Generic.ICollection<int>
	// System.Collections.Generic.ICollection<object>
	// System.Collections.Generic.IComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IComparer<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IComparer<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IComparer<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IComparer<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IComparer<UnityEngine.Vector2>
	// System.Collections.Generic.IComparer<UnityEngine.Vector3>
	// System.Collections.Generic.IComparer<int>
	// System.Collections.Generic.IComparer<object>
	// System.Collections.Generic.IDictionary<int,object>
	// System.Collections.Generic.IEnumerable<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEnumerable<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerable<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerable<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Generic.IEnumerable<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IEnumerable<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerable<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Core.Core.StateMachine.Collector.StateMachineToken,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Core.Core.StateMachine.Collector.StateMachineToken>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerable<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerable<int>
	// System.Collections.Generic.IEnumerable<object>
	// System.Collections.Generic.IEnumerator<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEnumerator<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerator<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerator<LayerBase.Core.Event.Event<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>>
	// System.Collections.Generic.IEnumerator<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.IEnumerator<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.IEnumerator<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Core.Core.StateMachine.Collector.StateMachineToken,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Core.Core.StateMachine.Collector.StateMachineToken>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerator<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerator<int>
	// System.Collections.Generic.IEnumerator<object>
	// System.Collections.Generic.IEqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.IEqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.IEqualityComparer<Core.Core.StateMachine.Collector.StateMachineToken>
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
	// System.Collections.Generic.IList<int>
	// System.Collections.Generic.IList<object>
	// System.Collections.Generic.KeyValuePair<Core.Core.Collector.CharacterToken,object>
	// System.Collections.Generic.KeyValuePair<Core.Core.StatModifier.Equip.Collector.EquipToken,object>
	// System.Collections.Generic.KeyValuePair<Core.Core.StateMachine.Collector.StateMachineToken,object>
	// System.Collections.Generic.KeyValuePair<LayerBase.Core.EventCatalogue.EventCategoryToken,int>
	// System.Collections.Generic.KeyValuePair<int,object>
	// System.Collections.Generic.KeyValuePair<object,Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.KeyValuePair<object,Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.KeyValuePair<object,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.List.Enumerator<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.List.Enumerator<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.List.Enumerator<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.List.Enumerator<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.List.Enumerator<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector2>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.List.Enumerator<int>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.List<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Collections.Generic.List<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Collections.Generic.List<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Collections.Generic.List<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Collections.Generic.List<UnityEngine.Vector2>
	// System.Collections.Generic.List<UnityEngine.Vector3>
	// System.Collections.Generic.List<int>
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
	// System.Collections.Generic.ObjectEqualityComparer<Arch.Core.EntityData>
	// System.Collections.Generic.ObjectEqualityComparer<Core.Core.Collector.CharacterToken>
	// System.Collections.Generic.ObjectEqualityComparer<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Collections.Generic.ObjectEqualityComparer<Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Collections.Generic.ObjectEqualityComparer<LayerBase.Core.EventCatalogue.EventCategoryToken>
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
	// System.Collections.ObjectModel.ReadOnlyCollection<int>
	// System.Collections.ObjectModel.ReadOnlyCollection<object>
	// System.Comparison<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Comparison<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Comparison<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Comparison<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Comparison<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Comparison<UnityEngine.Vector2>
	// System.Comparison<UnityEngine.Vector3>
	// System.Comparison<int>
	// System.Comparison<object>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
	// System.Func<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
	// System.Func<System.ValueTuple<byte,object>>
	// System.Func<int,object,object>
	// System.Func<int,object>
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
	// System.Func<ulong,Core.Core.StateMachine.Collector.StateMachineToken>
	// System.Predicate<Core.Core.StatModifier.Equip.Collector.EquipToken>
	// System.Predicate<LayerBase.Core.EventStateTrace.SlotRef>
	// System.Predicate<LayerBase.Tools.Timer.FrequencyTask<Core.Core.Event.LocalCommend_CreateCharacter>>
	// System.Predicate<LayerBase.Tools.Timer.FrequencyTask<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>
	// System.Predicate<UI.TriangleOrbitAnimator.TriangleInstance>
	// System.Predicate<UnityEngine.Vector2>
	// System.Predicate<UnityEngine.Vector3>
	// System.Predicate<int>
	// System.Predicate<object>
	// System.ReadOnlySpan<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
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
	// System.Span.Enumerator<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
	// System.Span<Arch.LowLevel.Jagged.Bucket<Arch.Core.EntityData>>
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
		// System.Void Arch.ArchExtensions_Entity.Setter<Core.Entity.ViewComponent>(Arch.Core.Entity,RefEvent.RefAction<Core.Entity.ViewComponent>)
		// Core.Entity.IsDodgeComponent& Arch.Core.Archetype.Get<Core.Entity.IsDodgeComponent>(Arch.Core.Slot&)
		// Core.Entity.ViewComponent& Arch.Core.Archetype.Get<Core.Entity.ViewComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.GravityComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.GravityComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Arch.Core.Slot&)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& Arch.Core.Archetype.Get<Core.Graph.PhysicsWrapper.RigidbodyComponent>(Arch.Core.Slot&)
		// bool Arch.Core.Archetype.Has<Core.Entity.ViewComponent>()
		// bool Arch.Core.Archetype.Has<Core.Graph.PhysicsWrapper.CollisionToggleComponent>()
		// bool Arch.Core.Archetype.Has<Core.Graph.PhysicsWrapper.GravityComponent>()
		// bool Arch.Core.Archetype.Has<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>()
		// System.Void Arch.Core.Archetype.Set<Core.Entity.ViewComponent>(Arch.Core.Slot&,Core.Entity.ViewComponent&)
		// System.Void Arch.Core.Chunk.Copy<Core.Entity.ViewComponent>(int,Core.Entity.ViewComponent&)
		// Core.Entity.IsDodgeComponent& Arch.Core.Chunk.Get<Core.Entity.IsDodgeComponent>(int)
		// Core.Entity.ViewComponent& Arch.Core.Chunk.Get<Core.Entity.ViewComponent>(int)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(int)
		// Core.Graph.PhysicsWrapper.GravityComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.GravityComponent>(int)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(int)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(int)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(int)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& Arch.Core.Chunk.Get<Core.Graph.PhysicsWrapper.RigidbodyComponent>(int)
		// Core.Entity.IsDodgeComponent[] Arch.Core.Chunk.GetArray<Core.Entity.IsDodgeComponent>()
		// Core.Entity.ViewComponent[] Arch.Core.Chunk.GetArray<Core.Entity.ViewComponent>()
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.CollisionToggleComponent>()
		// Core.Graph.PhysicsWrapper.GravityComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.GravityComponent>()
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>()
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.PhysicsContactComponent>()
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>()
		// Core.Graph.PhysicsWrapper.RigidbodyComponent[] Arch.Core.Chunk.GetArray<Core.Graph.PhysicsWrapper.RigidbodyComponent>()
		// Core.Entity.IsDodgeComponent& Arch.Core.Chunk.GetFirst<Core.Entity.IsDodgeComponent>()
		// Core.Entity.ViewComponent& Arch.Core.Chunk.GetFirst<Core.Entity.ViewComponent>()
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.CollisionToggleComponent>()
		// Core.Graph.PhysicsWrapper.GravityComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.GravityComponent>()
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>()
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.PhysicsContactComponent>()
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>()
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& Arch.Core.Chunk.GetFirst<Core.Graph.PhysicsWrapper.RigidbodyComponent>()
		// int Arch.Core.Chunk.Index<Core.Entity.IsDodgeComponent>()
		// int Arch.Core.Chunk.Index<Core.Entity.ViewComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.CollisionToggleComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.GravityComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.PhysicsContactComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>()
		// int Arch.Core.Chunk.Index<Core.Graph.PhysicsWrapper.RigidbodyComponent>()
		// Core.Entity.IsDodgeComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Entity.IsDodgeComponent>(Arch.Core.Entity&)
		// Core.Entity.ViewComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Entity.ViewComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.GravityComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.GravityComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Arch.Core.Entity&)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& Arch.Core.Extensions.EntityExtensions.Get<Core.Graph.PhysicsWrapper.RigidbodyComponent>(Arch.Core.Entity&)
		// bool Arch.Core.Extensions.EntityExtensions.Has<Core.Entity.ViewComponent>(Arch.Core.Entity&)
		// bool Arch.Core.Extensions.EntityExtensions.Has<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Arch.Core.Entity&)
		// bool Arch.Core.Extensions.EntityExtensions.Has<Core.Graph.PhysicsWrapper.GravityComponent>(Arch.Core.Entity&)
		// bool Arch.Core.Extensions.EntityExtensions.Has<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Arch.Core.Entity&)
		// System.Void Arch.Core.Extensions.EntityExtensions.Set<Core.Entity.ViewComponent>(Arch.Core.Entity&,Core.Entity.ViewComponent&)
		// Core.Entity.IsDodgeComponent& Arch.Core.World.Get<Core.Entity.IsDodgeComponent>(Arch.Core.Entity)
		// Core.Entity.ViewComponent& Arch.Core.World.Get<Core.Entity.ViewComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.GravityComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.GravityComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Arch.Core.Entity)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& Arch.Core.World.Get<Core.Graph.PhysicsWrapper.RigidbodyComponent>(Arch.Core.Entity)
		// Arch.Core.Events.Events<Core.Entity.ViewComponent>& modreq(System.Runtime.InteropServices.InAttribute) Arch.Core.World.GetEvents<Core.Entity.ViewComponent>()
		// bool Arch.Core.World.Has<Core.Entity.ViewComponent>(Arch.Core.Entity)
		// bool Arch.Core.World.Has<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Arch.Core.Entity)
		// bool Arch.Core.World.Has<Core.Graph.PhysicsWrapper.GravityComponent>(Arch.Core.Entity)
		// bool Arch.Core.World.Has<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Arch.Core.Entity)
		// System.Void Arch.Core.World.OnComponentSet<Core.Entity.ViewComponent>(Arch.Core.Entity)
		// System.Void Arch.Core.World.Set<Core.Entity.ViewComponent>(Arch.Core.Entity,Core.Entity.ViewComponent&)
		// object Arch.Resource.ArchRes.Instantiate<object>(string,UnityEngine.Transform)
		// Cysharp.Threading.Tasks.UniTask<object> Arch.Resource.ArchRes.InstantiateAsync<object>(string,UnityEngine.Transform)
		// object Arch.Resource.IResProvider.Instantiate<object>(string,UnityEngine.Transform)
		// Cysharp.Threading.Tasks.UniTask<object> Arch.Resource.IResProvider.InstantiateAsync<object>(string,UnityEngine.Transform)
		// Core.Entity.IsDodgeComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Entity.IsDodgeComponent>(Core.Entity.IsDodgeComponent[])
		// Core.Entity.ViewComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Entity.ViewComponent>(Core.Entity.ViewComponent[])
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Core.Graph.PhysicsWrapper.CollisionToggleComponent[])
		// Core.Graph.PhysicsWrapper.GravityComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.GravityComponent>(Core.Graph.PhysicsWrapper.GravityComponent[])
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(Core.Graph.PhysicsWrapper.KinematicVelocityComponent[])
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(Core.Graph.PhysicsWrapper.PhysicsContactComponent[])
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Core.Graph.PhysicsWrapper.PhysicsProbeComponent[])
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReference<Core.Graph.PhysicsWrapper.RigidbodyComponent>(Core.Graph.PhysicsWrapper.RigidbodyComponent[])
		// int& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReferenceAt<int>(int[],int)
		// object& CommunityToolkit.HighPerformance.ArrayExtensions.DangerousGetReferenceAt<object>(object[],int)
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Entity.IsDodgeComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Entity.ViewComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.CollisionToggleComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.GravityComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.PhysicsContactComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<Core.Graph.PhysicsWrapper.RigidbodyComponent>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<int>()
		// System.IntPtr CommunityToolkit.HighPerformance.Helpers.Internals.RuntimeHelpers.GetArrayDataByteOffset<object>()
		// Core.Entity.IsDodgeComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Entity.IsDodgeComponent>(object,System.IntPtr)
		// Core.Entity.ViewComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Entity.ViewComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.GravityComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.GravityComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(object,System.IntPtr)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<Core.Graph.PhysicsWrapper.RigidbodyComponent>(object,System.IntPtr)
		// int& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<int>(object,System.IntPtr)
		// object& CommunityToolkit.HighPerformance.Helpers.ObjectMarshal.DangerousGetObjectDataReferenceAt<object>(object,System.IntPtr)
		// Core.Core.Collector.CharacterToken Core.Core.Collector.CharacterCollector.GetToken<object>()
		// Core.Core.Collector.CharacterToken Core.Core.Collector.TypeCollector<Core.Core.Collector.CharacterToken,object>.GetToken<object>()
		// Core.Core.StatModifier.Equip.Collector.EquipToken Core.Core.Collector.TypeCollector<Core.Core.StatModifier.Equip.Collector.EquipToken,object>.GetToken<object>()
		// Core.Core.StateMachine.Collector.StateMachineToken Core.Core.Collector.TypeCollector<Core.Core.StateMachine.Collector.StateMachineToken,object>.GetToken<object>()
		// System.Void Core.Core.Manager.CharacterStateManager.ChangeState<object,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo>(Core.Entity.Character,Core.Core.StateMachine.Collector.StateMachineToken,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo,System.Action<object,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo>)
		// Core.Core.StatModifier.Equip.Collector.EquipToken Core.Core.StatModifier.Equip.Collector.EquipCollector.GetToken<object>()
		// Core.Core.StateMachine.Collector.StateMachineToken Core.Core.StateMachine.Collector.StateMachineCollector.GetToken<object>()
		// System.Void Core.Core.StateMachine.StateMachineShell.StateMachineShell.ChangeEquipState<object>()
		// System.Void Core.Core.StateMachine.StateMachineShell.StateMachineShell.ChangeState<object,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo>(Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo,System.Action<object,Assets.HotFix.Test.CharacterTest.StateMachine.Character.DodgeEnterInfo>)
		// System.Void Core.Core.StateMachine.StateMachineShell.StateMachineShell.ChangeState<object>()
		// object Core.Interactive.UI.Tools.UITools.UITool.FindComponentInChild<object>(UnityEngine.GameObject,string,bool,System.StringComparison)
		// System.Void Events.HU_EVENTBUS.Publish<Test.AfterGameStart>(Test.AfterGameStart&)
		// System.Void LayerBase.Async.LBTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__0&)
		// System.Void LayerBase.Async.LBTaskMethodBuilder.Start<Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__0>(Assets.HotFix.Test.CharacterTest.Character.TestCharacter.<Init>d__0&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&,LayerBase.Core.EventStateTrace.EventState&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Core.Event.EventDispatcher.Dispatch<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&,LayerBase.Core.EventStateTrace.EventState&)
		// LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent> LayerBase.Core.Event.EventDispatcher.GetBucket<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>()
		// System.Void LayerBase.Core.Event.EventDispatcher.Subscribe<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>(LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>)
		// bool LayerBase.Core.Event.EventDispatcher.TryGetBucket<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// bool LayerBase.Core.Event.EventDispatcher.TryGetBucket<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.EventDispatcher.HandlerBucket<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>(LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>&)
		// LayerBase.Core.EventStateTrace.EventStateToken LayerBase.Core.EventStateTrace.EventStateTracer.Register<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>&)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>(LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// System.Void LayerBase.Core.PolledEventContainer.PooledEventContainer.Post<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// object LayerBase.DI.ServiceProvider.Get<object>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>()
		// LayerBase.Core.EventCatalogue.EventCategoryToken LayerBase.Event.EventMetaData.EventMetaDataHandler.Category<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>()
		// LayerBase.Event.EventMetaData.IEventMetaData LayerBase.Event.EventMetaData.EventMetaDataHandler.ResolveMetaData<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Event.EventMetaData.IEventMetaData LayerBase.Event.EventMetaData.EventMetaDataHandler.ResolveMetaData<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>()
		// LayerBase.Event.EventMetaData.IEventMetaData LayerBase.Event.EventMetaData.EventMetaDataHandler.ResolveMetaData<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// LayerBase.Event.EventMetaData.IEventMetaData LayerBase.Event.EventMetaData.EventMetaDataHandler.ResolveMetaData<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>()
		// LayerBase.Event.EventMetaData.IEventMetaData LayerBase.Event.EventMetaData.EventMetaDataHandler.ResolveMetaData<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>()
		// LayerBase.Layers.Layer LayerBase.LayerHub.LayerHub.ResolveInstance<object>()
		// System.Void LayerBase.Layers.Layer.<Drop>b__43_0<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Layers.Layer.<Drop>b__43_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// LayerBase.Layers.Layer LayerBase.Layers.Layer.<DropInternal>b__47_0<Core.Core.Event.LocalCommend_CreateCharacter>()
		// LayerBase.Layers.Layer LayerBase.Layers.Layer.<DropInternal>b__47_0<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>()
		// System.Void LayerBase.Layers.Layer.<DropInternal>b__47_1<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// System.Void LayerBase.Layers.Layer.<DropInternal>b__47_1<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// LayerBase.Core.Event.EventHandledState LayerBase.Layers.Layer.Dispatch<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// LayerBase.Core.Event.EventHandledState LayerBase.Layers.Layer.Dispatch<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// System.Void LayerBase.Layers.Layer.Drop<Core.Core.Event.LocalCommend_CreateCharacter>(Core.Core.Event.LocalCommend_CreateCharacter&)
		// System.Void LayerBase.Layers.Layer.Drop<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent&)
		// System.Void LayerBase.Layers.Layer.DropInternal<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.DropInternal<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// LayerBase.Layers.LayerMetaData.LayerDispatchStrategy LayerBase.Layers.Layer.GetLayerStrategy<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>)
		// LayerBase.Layers.LayerMetaData.LayerDispatchStrategy LayerBase.Layers.Layer.GetLayerStrategy<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>)
		// object LayerBase.Layers.Layer.GetService<object>()
		// System.Void LayerBase.Layers.Layer.PostDrop<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>(Core.Graph.Camera.LocalCommend_TurnInPlaceEvent&)
		// System.Void LayerBase.Layers.Layer.PostDrop<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.PostDrop<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&)
		// System.Void LayerBase.Layers.Layer.ProcessEventDirectionally<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&,System.Func<LayerBase.Layers.Layer>,System.Action<LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>,System.Action<LayerBase.Layers.Layer,LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>>)
		// System.Void LayerBase.Layers.Layer.ProcessEventDirectionally<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>(LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>&,System.Func<LayerBase.Layers.Layer>,System.Action<LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>,System.Action<LayerBase.Layers.Layer,LayerBase.Core.Event.Event<Core.InputSystem.Event.InteractLayerEvent.LocalCommend_SwitchInputSystemEvent>>)
		// System.Void LayerBase.Layers.Layer.Subscribe<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>(LayerBase.Core.EventHandler.EventHandleDelegate<Core.Net.NetEvent.ClientEvent.LocalManagerSceneChangingEvent>)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<Core.Core.Event.LocalCommend_CreateCharacter>(LayerBase.Core.Event.Event<Core.Core.Event.LocalCommend_CreateCharacter>&)
		// System.Void LayerBase.Layers.Layer.TryAttachTrace<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>(LayerBase.Core.Event.Event<Core.Graph.Camera.LocalCommend_TurnInPlaceEvent>&)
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
		// System.Void System.Array.Resize<object>(object[]&,int)
		// Core.Entity.IsDodgeComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Entity.IsDodgeComponent>(Core.Entity.IsDodgeComponent&,int)
		// Core.Entity.ViewComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Entity.ViewComponent>(Core.Entity.ViewComponent&,int)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.CollisionToggleComponent>(Core.Graph.PhysicsWrapper.CollisionToggleComponent&,int)
		// Core.Graph.PhysicsWrapper.GravityComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.GravityComponent>(Core.Graph.PhysicsWrapper.GravityComponent&,int)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(Core.Graph.PhysicsWrapper.KinematicVelocityComponent&,int)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.PhysicsContactComponent>(Core.Graph.PhysicsWrapper.PhysicsContactComponent&,int)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(Core.Graph.PhysicsWrapper.PhysicsProbeComponent&,int)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& System.Runtime.CompilerServices.Unsafe.Add<Core.Graph.PhysicsWrapper.RigidbodyComponent>(Core.Graph.PhysicsWrapper.RigidbodyComponent&,int)
		// int& System.Runtime.CompilerServices.Unsafe.Add<int>(int&,System.IntPtr)
		// object& System.Runtime.CompilerServices.Unsafe.Add<object>(object&,System.IntPtr)
		// byte& System.Runtime.CompilerServices.Unsafe.AddByteOffset<byte>(byte&,System.IntPtr)
		// Core.Entity.IsDodgeComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Entity.IsDodgeComponent>(byte&)
		// Core.Entity.ViewComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Entity.ViewComponent>(byte&)
		// Core.Graph.PhysicsWrapper.CollisionToggleComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.CollisionToggleComponent>(byte&)
		// Core.Graph.PhysicsWrapper.GravityComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.GravityComponent>(byte&)
		// Core.Graph.PhysicsWrapper.KinematicVelocityComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.KinematicVelocityComponent>(byte&)
		// Core.Graph.PhysicsWrapper.PhysicsContactComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.PhysicsContactComponent>(byte&)
		// Core.Graph.PhysicsWrapper.PhysicsProbeComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.PhysicsProbeComponent>(byte&)
		// Core.Graph.PhysicsWrapper.RigidbodyComponent& System.Runtime.CompilerServices.Unsafe.As<byte,Core.Graph.PhysicsWrapper.RigidbodyComponent>(byte&)
		// System.Threading.Volatile.VolatileObject& System.Runtime.CompilerServices.Unsafe.As<object,System.Threading.Volatile.VolatileObject>(object&)
		// int& System.Runtime.CompilerServices.Unsafe.As<byte,int>(byte&)
		// object& System.Runtime.CompilerServices.Unsafe.As<byte,object>(byte&)
		// object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.GameObject.AddComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
	}
}