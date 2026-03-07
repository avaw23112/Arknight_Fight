#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Arch.Compilation.Editor
{
	/// <summary>
	/// 系统可视化 Section（支持顶层混排：单系统 + 集合）。
	/// 规则：
	/// 1) 同一系统只能出现一次；
	/// 2) 新系统自动追加到未分组尾部；
	/// 3) 消失系统移除记录；
	/// 4) 删除非空集合时，集合内系统移动到未分组尾部；
	/// 5) 最终会扁平化写回原始系统顺序列表供运行时使用。
	/// </summary>
	public abstract class BaseSystemSection : IConfigSection
	{
		private const string UngroupedLabel = "未分组";

		protected string sectionName;
		protected string propertyPath;
		protected string layoutPropertyPath;
		protected List<string> systemNames;
		protected IEnumerable<Type> systems;

		private readonly Dictionary<string, bool> _collectionFoldouts = new();
		private string _validationMessage;

		public string SectionName => sectionName;

		protected BaseSystemSection(
			string sectionName,
			string propertyPath,
			string layoutPropertyPath,
			IEnumerable<Type> systems)
		{
			this.sectionName = sectionName;
			this.propertyPath = propertyPath;
			this.layoutPropertyPath = layoutPropertyPath;
			this.systems = systems;
			systemNames = systems.Select(t => t.FullName).ToList();
		}

		public void OnGUI(SerializedObject so)
		{
			var orderProp = so.FindProperty(propertyPath);
			var layoutProp = so.FindProperty(layoutPropertyPath);

			if (orderProp == null)
			{
				EditorGUILayout.HelpBox($"未找到字段: {propertyPath}", MessageType.Error);
				return;
			}

			if (layoutProp == null)
			{
				EditorGUILayout.HelpBox($"未找到字段: {layoutPropertyPath}", MessageType.Error);
				return;
			}

			_validationMessage = null;
			bool changed = false;

			changed |= SyncLayoutWithSystems(orderProp, layoutProp);
			changed |= DrawToolbar(layoutProp);
			changed |= DrawTopLevel(layoutProp);
			changed |= FlattenLayoutToOrder(orderProp, layoutProp);

			if (changed)
			{
				so.ApplyModifiedProperties();
				EditorUtility.SetDirty(so.targetObject);
			}

			if (!string.IsNullOrEmpty(_validationMessage))
			{
				EditorGUILayout.HelpBox(_validationMessage, MessageType.Warning);
			}
		}

		private bool DrawToolbar(SerializedProperty layoutProp)
		{
			EditorGUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			bool clicked = GUILayout.Button("新增集合", GUILayout.Width(100));
			EditorGUILayout.EndHorizontal();

			if (!clicked) return false;

			CreateCollection(layoutProp);
			return true;
		}

		private bool DrawTopLevel(SerializedProperty layoutProp)
		{
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			if (topLevelProp == null || collectionsProp == null) return false;

			if (topLevelProp.arraySize == 0)
			{
				EditorGUILayout.HelpBox("暂无系统。", MessageType.Info);
				return false;
			}

			bool changed = false;

			for (int i = 0; i < topLevelProp.arraySize; i++)
			{
				var itemProp = topLevelProp.GetArrayElementAtIndex(i);
				var isCollectionProp = itemProp.FindPropertyRelative("isCollection");
				var valueProp = itemProp.FindPropertyRelative("value");
				if (isCollectionProp == null || valueProp == null) continue;

				if (isCollectionProp.boolValue)
				{
					if (DrawCollectionTopItem(layoutProp, topLevelProp, collectionsProp, i, valueProp.stringValue, ref changed))
					{
						return true;
					}
				}
				else
				{
					if (DrawSingleTopItem(layoutProp, topLevelProp, i, valueProp.stringValue))
					{
						return true;
					}
				}
			}

			return changed;
		}

		private bool DrawSingleTopItem(
			SerializedProperty layoutProp,
			SerializedProperty topLevelProp,
			int topIndex,
			string systemFullName)
		{
			EditorGUILayout.BeginVertical("box");
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField($"{topIndex + 1}. {ToDisplayName(systemFullName)}", EditorStyles.boldLabel);
			if (DrawOrderButtons(topLevelProp, topIndex))
			{
				EditorGUILayout.EndHorizontal();
				EditorGUILayout.EndVertical();
				return true;
			}
			EditorGUILayout.EndHorizontal();
			EditorGUILayout.LabelField(systemFullName, EditorStyles.miniLabel);

			var options = BuildTargetOptions(layoutProp, out var collectionIds);
			int selected = EditorGUILayout.Popup("归属", 0, options);
			EditorGUILayout.EndVertical();

			if (selected <= 0) return false;

			MoveTopSingleToCollection(layoutProp, topIndex, collectionIds[selected - 1]);
			return true;
		}

		private bool DrawCollectionTopItem(
			SerializedProperty layoutProp,
			SerializedProperty topLevelProp,
			SerializedProperty collectionsProp,
			int topIndex,
			string collectionId,
			ref bool changed)
		{
			int collectionIndex = GetCollectionIndexById(collectionsProp, collectionId);
			if (collectionIndex < 0)
			{
				topLevelProp.DeleteArrayElementAtIndex(topIndex);
				return true;
			}

			var collectionProp = collectionsProp.GetArrayElementAtIndex(collectionIndex);
			var idProp = collectionProp.FindPropertyRelative("id");
			var nameProp = collectionProp.FindPropertyRelative("name");
			if (idProp == null || nameProp == null) return false;

			string currentId = idProp.stringValue;
			if (!_collectionFoldouts.TryGetValue(currentId, out bool foldout))
			{
				foldout = true;
			}

			EditorGUILayout.BeginVertical("box");
			EditorGUILayout.BeginHorizontal();
			foldout = EditorGUILayout.Foldout(foldout, $"{topIndex + 1}. 集合: {nameProp.stringValue}", true);
			_collectionFoldouts[currentId] = foldout;
			if (DrawOrderButtons(topLevelProp, topIndex))
			{
				EditorGUILayout.EndHorizontal();
				EditorGUILayout.EndVertical();
				return true;
			}

			if (GUILayout.Button("删除集合", GUILayout.Width(80)))
			{
				DeleteCollection(layoutProp, topIndex, collectionIndex);
				EditorGUILayout.EndHorizontal();
				EditorGUILayout.EndVertical();
				return true;
			}
			EditorGUILayout.EndHorizontal();

			string editedName = EditorGUILayout.TextField("名称", nameProp.stringValue);
			if (editedName != nameProp.stringValue)
			{
				if (TryRenameCollection(collectionsProp, currentId, nameProp, editedName))
				{
					changed = true;
				}
			}

			if (foldout)
			{
				if (DrawCollectionSystems(layoutProp, collectionProp, currentId))
				{
					EditorGUILayout.EndVertical();
					return true;
				}
			}

			EditorGUILayout.EndVertical();
			return false;
		}

		private bool DrawCollectionSystems(
			SerializedProperty layoutProp,
			SerializedProperty collectionProp,
			string currentCollectionId)
		{
			var systemsProp = collectionProp.FindPropertyRelative("systems");
			if (systemsProp == null) return false;

			if (systemsProp.arraySize == 0)
			{
				EditorGUILayout.LabelField("（空集合）", EditorStyles.miniLabel);
				return false;
			}

			var options = BuildTargetOptions(layoutProp, out var collectionIds);
			int currentTarget = GetCollectionOptionIndex(collectionIds, currentCollectionId);

			for (int i = 0; i < systemsProp.arraySize; i++)
			{
				var sysProp = systemsProp.GetArrayElementAtIndex(i);
				string systemName = sysProp.stringValue;

				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(18);
				EditorGUILayout.LabelField($"{i + 1}. {ToDisplayName(systemName)}");
				if (DrawOrderButtons(systemsProp, i))
				{
					EditorGUILayout.EndHorizontal();
					return true;
				}
				int selected = EditorGUILayout.Popup(currentTarget, options, GUILayout.Width(160));
				EditorGUILayout.EndHorizontal();
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(18);
				EditorGUILayout.LabelField(systemName, EditorStyles.miniLabel);
				EditorGUILayout.EndHorizontal();

				if (selected == currentTarget) continue;

				string targetCollectionId = selected == 0 ? null : collectionIds[selected - 1];
				MoveCollectionSystem(layoutProp, currentCollectionId, i, targetCollectionId);
				return true;
			}

			return false;
		}

		private bool TryRenameCollection(
			SerializedProperty collectionsProp,
			string selfId,
			SerializedProperty nameProp,
			string newName)
		{
			string trimmed = (newName ?? "").Trim();
			if (string.IsNullOrEmpty(trimmed))
			{
				_validationMessage = "集合名不能为空。";
				return false;
			}

			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var col = collectionsProp.GetArrayElementAtIndex(i);
				var idProp = col.FindPropertyRelative("id");
				var otherNameProp = col.FindPropertyRelative("name");
				if (idProp == null || otherNameProp == null) continue;
				if (idProp.stringValue == selfId) continue;

				if (otherNameProp.stringValue == trimmed)
				{
					_validationMessage = $"集合名已存在: {trimmed}";
					return false;
				}
			}

			nameProp.stringValue = trimmed;
			return true;
		}

		private bool DrawOrderButtons(SerializedProperty listProp, int index)
		{
			if (GUILayout.Button("↑", GUILayout.Width(24)) && index > 0)
			{
				listProp.MoveArrayElement(index, index - 1);
				return true;
			}
			if (GUILayout.Button("↓", GUILayout.Width(24)) && index < listProp.arraySize - 1)
			{
				listProp.MoveArrayElement(index, index + 1);
				return true;
			}
			return false;
		}

		private bool SyncLayoutWithSystems(SerializedProperty orderProp, SerializedProperty layoutProp)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (collectionsProp == null || topLevelProp == null) return false;

			bool changed = false;
			var available = new HashSet<string>(systemNames);
			var collectionIdSet = new HashSet<string>();

			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var collectionProp = collectionsProp.GetArrayElementAtIndex(i);
				var idProp = collectionProp.FindPropertyRelative("id");
				var systemsProp = collectionProp.FindPropertyRelative("systems");
				if (idProp == null || systemsProp == null) continue;

				string id = idProp.stringValue;
				if (string.IsNullOrEmpty(id) || !collectionIdSet.Add(id))
				{
					id = Guid.NewGuid().ToString("N");
					idProp.stringValue = id;
					collectionIdSet.Add(id);
					changed = true;
				}

				var localSet = new HashSet<string>();
				for (int s = systemsProp.arraySize - 1; s >= 0; s--)
				{
					string name = systemsProp.GetArrayElementAtIndex(s).stringValue;
					if (!available.Contains(name) || !localSet.Add(name))
					{
						systemsProp.DeleteArrayElementAtIndex(s);
						changed = true;
					}
				}
			}

			var canonical = new List<TopItem>();
			var assignedSystems = new HashSet<string>();
			var seenTopCollections = new HashSet<string>();

			bool noLayoutDefined = topLevelProp.arraySize == 0 && !HasAnyCollectionMembers(collectionsProp);
			if (noLayoutDefined)
			{
				for (int i = 0; i < orderProp.arraySize; i++)
				{
					string name = orderProp.GetArrayElementAtIndex(i).stringValue;
					if (!available.Contains(name) || !assignedSystems.Add(name)) continue;
					canonical.Add(TopItem.Single(name));
				}
			}

			for (int i = 0; i < topLevelProp.arraySize; i++)
			{
				var itemProp = topLevelProp.GetArrayElementAtIndex(i);
				var isCollectionProp = itemProp.FindPropertyRelative("isCollection");
				var valueProp = itemProp.FindPropertyRelative("value");
				if (isCollectionProp == null || valueProp == null) continue;

				if (isCollectionProp.boolValue)
				{
					string colId = valueProp.stringValue;
					if (!collectionIdSet.Contains(colId) || !seenTopCollections.Add(colId))
					{
						changed = true;
						continue;
					}

					canonical.Add(TopItem.Collection(colId));
					int idx = GetCollectionIndexById(collectionsProp, colId);
					if (idx >= 0)
					{
						var systemsProp = collectionsProp.GetArrayElementAtIndex(idx).FindPropertyRelative("systems");
						changed |= PruneCollectionByAssigned(systemsProp, available, assignedSystems);
					}
					continue;
				}

				string systemName = valueProp.stringValue;
				if (!available.Contains(systemName) || !assignedSystems.Add(systemName))
				{
					changed = true;
					continue;
				}

				canonical.Add(TopItem.Single(systemName));
			}

			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var collectionProp = collectionsProp.GetArrayElementAtIndex(i);
				var idProp = collectionProp.FindPropertyRelative("id");
				if (idProp == null) continue;

				string colId = idProp.stringValue;
				if (!seenTopCollections.Contains(colId))
				{
					canonical.Add(TopItem.Collection(colId));
					seenTopCollections.Add(colId);
					changed = true;

					var systemsProp = collectionProp.FindPropertyRelative("systems");
					changed |= PruneCollectionByAssigned(systemsProp, available, assignedSystems);
				}
			}

			foreach (string name in systemNames)
			{
				if (!available.Contains(name) || !assignedSystems.Add(name)) continue;
				canonical.Add(TopItem.Single(name));
				changed = true;
			}

			changed |= RewriteTopLevel(topLevelProp, canonical);
			return changed;
		}

		private bool PruneCollectionByAssigned(
			SerializedProperty systemsProp,
			HashSet<string> available,
			HashSet<string> assigned)
		{
			if (systemsProp == null) return false;
			bool changed = false;

			for (int i = 0; i < systemsProp.arraySize; i++)
			{
				string name = systemsProp.GetArrayElementAtIndex(i).stringValue;
				if (!available.Contains(name) || !assigned.Add(name))
				{
					systemsProp.DeleteArrayElementAtIndex(i);
					i--;
					changed = true;
				}
			}

			return changed;
		}

		private bool RewriteTopLevel(SerializedProperty topLevelProp, List<TopItem> canonical)
		{
			bool changed = false;
			if (topLevelProp.arraySize != canonical.Count)
			{
				topLevelProp.arraySize = canonical.Count;
				changed = true;
			}

			for (int i = 0; i < canonical.Count; i++)
			{
				var itemProp = topLevelProp.GetArrayElementAtIndex(i);
				var isCollectionProp = itemProp.FindPropertyRelative("isCollection");
				var valueProp = itemProp.FindPropertyRelative("value");
				if (isCollectionProp == null || valueProp == null) continue;

				if (isCollectionProp.boolValue != canonical[i].IsCollection)
				{
					isCollectionProp.boolValue = canonical[i].IsCollection;
					changed = true;
				}

				if (valueProp.stringValue != canonical[i].Value)
				{
					valueProp.stringValue = canonical[i].Value;
					changed = true;
				}
			}

			return changed;
		}

		private bool FlattenLayoutToOrder(SerializedProperty orderProp, SerializedProperty layoutProp)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (collectionsProp == null || topLevelProp == null) return false;

			var flattened = new List<string>();
			var set = new HashSet<string>();

			for (int i = 0; i < topLevelProp.arraySize; i++)
			{
				var itemProp = topLevelProp.GetArrayElementAtIndex(i);
				var isCollectionProp = itemProp.FindPropertyRelative("isCollection");
				var valueProp = itemProp.FindPropertyRelative("value");
				if (isCollectionProp == null || valueProp == null) continue;

				if (isCollectionProp.boolValue)
				{
					int colIdx = GetCollectionIndexById(collectionsProp, valueProp.stringValue);
					if (colIdx < 0) continue;
					var systemsProp = collectionsProp.GetArrayElementAtIndex(colIdx).FindPropertyRelative("systems");
					if (systemsProp == null) continue;

					for (int s = 0; s < systemsProp.arraySize; s++)
					{
						string name = systemsProp.GetArrayElementAtIndex(s).stringValue;
						if (set.Add(name))
						{
							flattened.Add(name);
						}
					}

					continue;
				}

				string systemName = valueProp.stringValue;
				if (set.Add(systemName))
				{
					flattened.Add(systemName);
				}
			}

			bool changed = false;
			if (orderProp.arraySize != flattened.Count)
			{
				orderProp.arraySize = flattened.Count;
				changed = true;
			}

			for (int i = 0; i < flattened.Count; i++)
			{
				var element = orderProp.GetArrayElementAtIndex(i);
				if (element.stringValue != flattened[i])
				{
					element.stringValue = flattened[i];
					changed = true;
				}
			}

			return changed;
		}

		private void CreateCollection(SerializedProperty layoutProp)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (collectionsProp == null || topLevelProp == null) return;

			string newId = Guid.NewGuid().ToString("N");
			int index = collectionsProp.arraySize;
			collectionsProp.InsertArrayElementAtIndex(index);
			var col = collectionsProp.GetArrayElementAtIndex(index);

			col.FindPropertyRelative("id").stringValue = newId;
			col.FindPropertyRelative("name").stringValue = GetUniqueCollectionName(collectionsProp, "新集合");
			col.FindPropertyRelative("systems").arraySize = 0;

			AppendTopCollection(topLevelProp, newId);
			_collectionFoldouts[newId] = true;
		}

		private void DeleteCollection(SerializedProperty layoutProp, int topIndex, int collectionIndex)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (collectionsProp == null || topLevelProp == null) return;

			var col = collectionsProp.GetArrayElementAtIndex(collectionIndex);
			var idProp = col.FindPropertyRelative("id");
			var systemsProp = col.FindPropertyRelative("systems");
			string collectionId = idProp?.stringValue;
			var movedSystems = new List<string>();
			if (systemsProp != null)
			{
				for (int i = 0; i < systemsProp.arraySize; i++)
				{
					movedSystems.Add(systemsProp.GetArrayElementAtIndex(i).stringValue);
				}
			}

			topLevelProp.DeleteArrayElementAtIndex(topIndex);
			collectionsProp.DeleteArrayElementAtIndex(collectionIndex);
			if (!string.IsNullOrEmpty(collectionId))
			{
				_collectionFoldouts.Remove(collectionId);
			}

			foreach (var name in movedSystems)
			{
				AppendTopSingleIfMissing(layoutProp, name);
			}
		}

		private void MoveTopSingleToCollection(SerializedProperty layoutProp, int topIndex, string targetCollectionId)
		{
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			if (topLevelProp == null || collectionsProp == null) return;

			if (topIndex < 0 || topIndex >= topLevelProp.arraySize) return;
			var item = topLevelProp.GetArrayElementAtIndex(topIndex);
			var nameProp = item.FindPropertyRelative("value");
			if (nameProp == null) return;

			string systemName = nameProp.stringValue;
			int targetIdx = GetCollectionIndexById(collectionsProp, targetCollectionId);
			if (targetIdx < 0) return;

			topLevelProp.DeleteArrayElementAtIndex(topIndex);
			var targetSystems = collectionsProp.GetArrayElementAtIndex(targetIdx).FindPropertyRelative("systems");
			AppendStringIfMissing(targetSystems, systemName);
		}

		private void MoveCollectionSystem(
			SerializedProperty layoutProp,
			string sourceCollectionId,
			int systemIndex,
			string targetCollectionId)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			if (collectionsProp == null) return;

			int sourceIdx = GetCollectionIndexById(collectionsProp, sourceCollectionId);
			if (sourceIdx < 0) return;

			var sourceSystems = collectionsProp.GetArrayElementAtIndex(sourceIdx).FindPropertyRelative("systems");
			if (sourceSystems == null || systemIndex < 0 || systemIndex >= sourceSystems.arraySize) return;

			string systemName = sourceSystems.GetArrayElementAtIndex(systemIndex).stringValue;
			sourceSystems.DeleteArrayElementAtIndex(systemIndex);

			if (string.IsNullOrEmpty(targetCollectionId))
			{
				AppendTopSingleIfMissing(layoutProp, systemName);
				return;
			}

			int targetIdx = GetCollectionIndexById(collectionsProp, targetCollectionId);
			if (targetIdx < 0)
			{
				AppendTopSingleIfMissing(layoutProp, systemName);
				return;
			}

			var targetSystems = collectionsProp.GetArrayElementAtIndex(targetIdx).FindPropertyRelative("systems");
			AppendStringIfMissing(targetSystems, systemName);
		}

		private void AppendTopSingleIfMissing(SerializedProperty layoutProp, string systemName)
		{
			if (ContainsSystem(layoutProp, systemName)) return;

			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (topLevelProp == null) return;

			int idx = topLevelProp.arraySize;
			topLevelProp.InsertArrayElementAtIndex(idx);
			var item = topLevelProp.GetArrayElementAtIndex(idx);
			item.FindPropertyRelative("isCollection").boolValue = false;
			item.FindPropertyRelative("value").stringValue = systemName;
		}

		private void AppendTopCollection(SerializedProperty topLevelProp, string collectionId)
		{
			int idx = topLevelProp.arraySize;
			topLevelProp.InsertArrayElementAtIndex(idx);
			var item = topLevelProp.GetArrayElementAtIndex(idx);
			item.FindPropertyRelative("isCollection").boolValue = true;
			item.FindPropertyRelative("value").stringValue = collectionId;
		}

		private void AppendStringIfMissing(SerializedProperty arrayProp, string value)
		{
			if (arrayProp == null) return;
			for (int i = 0; i < arrayProp.arraySize; i++)
			{
				if (arrayProp.GetArrayElementAtIndex(i).stringValue == value) return;
			}

			int idx = arrayProp.arraySize;
			arrayProp.InsertArrayElementAtIndex(idx);
			arrayProp.GetArrayElementAtIndex(idx).stringValue = value;
		}

		private bool ContainsSystem(SerializedProperty layoutProp, string systemName)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			var topLevelProp = layoutProp.FindPropertyRelative("topLevelItems");
			if (collectionsProp != null)
			{
				for (int i = 0; i < collectionsProp.arraySize; i++)
				{
					var systemsProp = collectionsProp.GetArrayElementAtIndex(i).FindPropertyRelative("systems");
					if (systemsProp == null) continue;
					for (int s = 0; s < systemsProp.arraySize; s++)
					{
						if (systemsProp.GetArrayElementAtIndex(s).stringValue == systemName)
						{
							return true;
						}
					}
				}
			}

			if (topLevelProp != null)
			{
				for (int i = 0; i < topLevelProp.arraySize; i++)
				{
					var item = topLevelProp.GetArrayElementAtIndex(i);
					var isCollection = item.FindPropertyRelative("isCollection");
					var value = item.FindPropertyRelative("value");
					if (isCollection == null || value == null) continue;
					if (!isCollection.boolValue && value.stringValue == systemName)
					{
						return true;
					}
				}
			}

			return false;
		}

		private int GetCollectionIndexById(SerializedProperty collectionsProp, string id)
		{
			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var col = collectionsProp.GetArrayElementAtIndex(i);
				var idProp = col.FindPropertyRelative("id");
				if (idProp != null && idProp.stringValue == id)
				{
					return i;
				}
			}
			return -1;
		}

		private bool HasAnyCollectionMembers(SerializedProperty collectionsProp)
		{
			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var systemsProp = collectionsProp.GetArrayElementAtIndex(i).FindPropertyRelative("systems");
				if (systemsProp != null && systemsProp.arraySize > 0)
				{
					return true;
				}
			}
			return false;
		}

		private string[] BuildTargetOptions(SerializedProperty layoutProp, out List<string> collectionIds)
		{
			var collectionsProp = layoutProp.FindPropertyRelative("collections");
			collectionIds = new List<string>();
			var options = new List<string> { UngroupedLabel };

			if (collectionsProp == null) return options.ToArray();

			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var col = collectionsProp.GetArrayElementAtIndex(i);
				var idProp = col.FindPropertyRelative("id");
				var nameProp = col.FindPropertyRelative("name");
				if (idProp == null || nameProp == null) continue;

				collectionIds.Add(idProp.stringValue);
				options.Add($"集合: {nameProp.stringValue}");
			}

			return options.ToArray();
		}

		private int GetCollectionOptionIndex(List<string> collectionIds, string collectionId)
		{
			int idx = collectionIds.IndexOf(collectionId);
			return idx < 0 ? 0 : idx + 1;
		}

		private string GetUniqueCollectionName(SerializedProperty collectionsProp, string baseName)
		{
			var nameSet = new HashSet<string>();
			for (int i = 0; i < collectionsProp.arraySize; i++)
			{
				var nameProp = collectionsProp.GetArrayElementAtIndex(i).FindPropertyRelative("name");
				if (nameProp != null)
				{
					nameSet.Add(nameProp.stringValue);
				}
			}

			if (!nameSet.Contains(baseName)) return baseName;

			int suffix = 2;
			while (nameSet.Contains($"{baseName} {suffix}"))
			{
				suffix++;
			}

			return $"{baseName} {suffix}";
		}

		private string ToDisplayName(string fullName)
		{
			if (string.IsNullOrEmpty(fullName)) return "(Unknown)";
			int idx = fullName.LastIndexOf('.');
			return idx >= 0 && idx < fullName.Length - 1 ? fullName[(idx + 1)..] : fullName;
		}

		private readonly struct TopItem
		{
			public readonly bool IsCollection;
			public readonly string Value;

			private TopItem(bool isCollection, string value)
			{
				IsCollection = isCollection;
				Value = value;
			}

			public static TopItem Collection(string id) => new TopItem(true, id);
			public static TopItem Single(string systemName) => new TopItem(false, systemName);
		}
	}
}

#endif
