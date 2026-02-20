#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using Core.Graph.Camera.Mono;
using UnityEditor;
using UnityEngine;
namespace Editor
{
    /*
     * FBX2020 骨骼命名标准（这里的语境）：
     * - 指“骨骼节点（Transform）的名字”采用常见的 FBX/UE/Mannequin 风格命名，比如 pelvis、spine_03、upperarm_l 等。
     * - 本工具的“标准”体现在：通过这些固定名字去定位骨骼节点，然后自动挂载碰撞体。
     *
     * 椭圆碰撞体（这里用 Unity 的 CapsuleCollider 来实现）：
     * - CapsuleCollider（胶囊体碰撞器）= 圆柱 + 两端半球，很多人也会口头叫“椭圆/胶囊碰撞体”。
     * - radius：半径（决定粗细）
     * - height：总高度（包含两端半球），注意必须 >= 2 * radius
     * - center：碰撞体中心点（相对挂载该 Collider 的 Transform 的本地坐标）
     * - direction：主轴方向（0=X，1=Y，2=Z），你要求“一律 X 轴”，所以这里固定为 0
     *
     * 镜像同步（你说的 Center 镜像 (1,-1)）：
     * - 这里按常见“左右对称”处理：右侧 center.x = -左侧 center.x（只翻转 X，Y/Z 不变）
     * - 这样 left 的中心偏移是 +x，那么 right 就会自动变成 -x
     */
    public class Fbx2020CapsuleColliderWindow : EditorWindow
    {
        // -----------------------------
        // 固定参数（按你的要求）
        // -----------------------------

        // FixedRadius：胶囊半径（单位一般按米），你要求固定 0.06
        private const float FixedRadius = 0.06f;

        // FixedDirection：胶囊主轴方向。CapsuleCollider.direction：0=X，1=Y，2=Z
        // 你要求“一律 X 轴”，所以固定为 0
        private const int FixedDirection = 0;

        // -----------------------------
        // 骨骼列表（FBX2020 常见命名）
        // -----------------------------

        // HeadBoneName：头部骨骼名字。你提到“头有关的部位都配置为 Head”
        // 但在当前需求里我们只显式处理 "head" 这个骨骼节点
        private const string HeadBoneName = "head";

        // 单独骨骼（无左右镜像）
        private static readonly string[] SingleBones =
        {
            "pelvis",
            "spine_03",
            HeadBoneName, // <- head 碰撞体/Tag 都会纳入
        };

        // 左右成对骨骼（需要镜像同步 Center）
        private static readonly BonePair[] PairedBones =
        {
            new BonePair("upperarm_l", "upperarm_r"),
            new BonePair("hand_l",     "hand_r"),
            new BonePair("calf_l",     "calf_r"),
            new BonePair("foot_l",     "foot_r"),
        };

        // -----------------------------
        // EditorWindow 状态
        // -----------------------------

        // skeletonRoot：骨架根节点（我们从它的子层级里按名字查骨骼 Transform）
        [SerializeField] private Transform skeletonRoot;

        // autoMirrorSync：窗口开启期间是否实时左右镜像同步 Collider
        [SerializeField] private bool autoMirrorSync = true;

        // lockRadiusAndDirection：是否锁定 radius 与 direction（满足你“固定参数”的要求）
        [SerializeField] private bool lockRadiusAndDirection = true;

        // boneMap：缓存 “骨骼名 -> Transform”
        private readonly Dictionary<string, Transform> boneMap = new Dictionary<string, Transform>(128);

        // lastSnapshots：左右骨骼 Collider 快照，用于判断哪一侧被你改动了
        private readonly Dictionary<string, ColliderSnapshot> lastSnapshots = new Dictionary<string, ColliderSnapshot>(128);

        // isApplying：防止镜像同步时递归触发 update
        private bool isApplying;

        // -----------------------------
        // 菜单入口
        // -----------------------------

        [MenuItem("Tools/FBX2020/Auto Capsule Colliders (X Axis)")]
        private static void Open()
        {
            GetWindow<Fbx2020CapsuleColliderWindow>(false, "FBX2020 Colliders", true);
        }

        // -----------------------------
        // 生命周期
        // -----------------------------

        private void OnEnable()
        {
            // EditorApplication.update：编辑器每帧回调
            // 作用：在窗口开启期间做 Collider 的左右镜像同步
            EditorApplication.update += OnEditorUpdate;

            if (skeletonRoot == null && Selection.activeTransform != null)
            {
                skeletonRoot = Selection.activeTransform;
                RebuildBoneCache();
            }
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnSelectionChange()
        {
            if (skeletonRoot == null && Selection.activeTransform != null)
            {
                skeletonRoot = Selection.activeTransform;
                RebuildBoneCache();
                Repaint();
            }
        }

        // -----------------------------
        // UI
        // -----------------------------

        private void OnGUI()
        {
            EditorGUILayout.Space(6);

            using (new EditorGUILayout.VerticalScope("box"))
            {
                EditorGUILayout.LabelField("目标骨架（Root）", EditorStyles.boldLabel);

                var newRoot = (Transform)EditorGUILayout.ObjectField(
                    "Skeleton Root",      // label：字段名
                    skeletonRoot,         // 当前值
                    typeof(Transform),    // 限制类型
                    true                  // allowSceneObjects：允许场景对象
                );

                if (newRoot != skeletonRoot)
                {
                    skeletonRoot = newRoot;
                    RebuildBoneCache();
                    lastSnapshots.Clear();
                }

                autoMirrorSync = EditorGUILayout.ToggleLeft(
                    "窗口开启期间：左右 Collider 实时镜像同步（Center.X 自动取反）",
                    autoMirrorSync
                );

                lockRadiusAndDirection = EditorGUILayout.ToggleLeft(
                    "锁定 Radius=0.06 且 Direction=X（防止手改跑偏）",
                    lockRadiusAndDirection
                );

                EditorGUILayout.Space(8);

                using (new EditorGUI.DisabledScope(skeletonRoot == null))
                {
                    // 重要：分成两个按钮，各自触发不同逻辑
                    if (GUILayout.Button("A) 创建/更新：CapsuleCollider（不处理 BodyTag）"))
                    {
                        CreateOrUpdateAllColliders();
                    }

                    if (GUILayout.Button("B) 绑定/更新：BodyTag（不处理 Collider）"))
                    {
                        CreateOrUpdateAllBodyTags();
                    }

                    if (GUILayout.Button("仅重建骨骼缓存（名字 -> Transform）"))
                    {
                        RebuildBoneCache();
                    }
                }
            }

            EditorGUILayout.Space(6);

            using (new EditorGUILayout.VerticalScope("box"))
            {
                EditorGUILayout.LabelField("BodyTag 自动赋值规则", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(
                    $"- bone == \"{HeadBoneName}\" -> BodyTag.LimbType = LimbType.Head\n" +
                    "- 其他在本工具列表内的骨骼 -> BodyTag.LimbType = LimbType.Body",
                    MessageType.Info
                );
            }
        }

        // -----------------------------
        // 按钮 A：只处理 Collider
        // -----------------------------

        private void CreateOrUpdateAllColliders()
        {
            if (skeletonRoot == null)
                return;

            // PrefabAsset 检测：避免直接改 Project 里的 FBX/Prefab 资产本体
            if (PrefabUtility.IsPartOfPrefabAsset(skeletonRoot.gameObject))
            {
                Debug.LogWarning("[FBX2020 Colliders] 当前 Root 是 Prefab/FBX 资产本体（Project 里的 asset）。请在场景实例或 Prefab Mode 中运行。");
                return;
            }

            RebuildBoneCache();

            // 单骨骼 Collider
            foreach (var boneName in SingleBones)
            {
                var t = GetBone(boneName);
                if (t == null)
                {
                    Debug.LogWarning($"[FBX2020 Colliders] 未找到骨骼：{boneName}");
                    continue;
                }

                var auto = ComputeAutoCapsule(t, FixedRadius);
                CreateOrUpdateCapsule(t, auto.center, auto.height);
            }

            // 成对骨骼 Collider（右侧 center.x 镜像）
            foreach (var pair in PairedBones)
            {
                var left = GetBone(pair.left);
                var right = GetBone(pair.right);

                if (left == null || right == null)
                {
                    Debug.LogWarning($"[FBX2020 Colliders] 未找到成对骨骼：{pair.left} / {pair.right}");
                    continue;
                }

                var autoLeft = ComputeAutoCapsule(left, FixedRadius);
                var centerL = autoLeft.center;
                var height = autoLeft.height;

                var centerR = MirrorCenterX(centerL);

                CreateOrUpdateCapsule(left, centerL, height);
                CreateOrUpdateCapsule(right, centerR, height);
            }

            // Collider 创建/更新后刷新快照，避免下一帧同步误判
            RefreshAllSnapshots();
        }

        // -----------------------------
        // 按钮 B：只处理 BodyTag
        // -----------------------------

        private void CreateOrUpdateAllBodyTags()
        {
            if (skeletonRoot == null)
                return;

            // BodyTag 同样不建议直接改 PrefabAsset
            if (PrefabUtility.IsPartOfPrefabAsset(skeletonRoot.gameObject))
            {
                Debug.LogWarning("[FBX2020 Colliders] 当前 Root 是 Prefab/FBX 资产本体（Project 里的 asset）。请在场景实例或 Prefab Mode 中运行。");
                return;
            }

            RebuildBoneCache();

            // 单骨骼 Tag
            foreach (var boneName in SingleBones)
            {
                var t = GetBone(boneName);
                if (t == null)
                {
                    Debug.LogWarning($"[FBX2020 Colliders] 未找到骨骼：{boneName}");
                    continue;
                }

                // 赋值规则：head -> Head，其他 -> Body
                var limb = (boneName == HeadBoneName) ? LimbType.Head : LimbType.Body;
                CreateOrUpdateBodyTag(t, limb);
            }

            // 成对骨骼 Tag：本需求里都标 Body
            foreach (var pair in PairedBones)
            {
                var left = GetBone(pair.left);
                var right = GetBone(pair.right);

                if (left == null || right == null)
                {
                    Debug.LogWarning($"[FBX2020 Colliders] 未找到成对骨骼：{pair.left} / {pair.right}");
                    continue;
                }

                CreateOrUpdateBodyTag(left, LimbType.Body);
                CreateOrUpdateBodyTag(right, LimbType.Body);
            }
        }

        // -----------------------------
        // 实时镜像同步（仅针对左右 Collider，不涉及 BodyTag）
        // -----------------------------

        private void OnEditorUpdate()
        {
            if (!autoMirrorSync)
                return;

            if (isApplying)
                return;

            if (skeletonRoot == null)
                return;

            if (boneMap.Count == 0)
                RebuildBoneCache();

            foreach (var pair in PairedBones)
            {
                var leftT = GetBone(pair.left);
                var rightT = GetBone(pair.right);

                if (leftT == null || rightT == null)
                    continue;

                // 这里用 GetOrAddCapsule 的原因：
                // - 你可能先开着窗口手动给其中一侧加 Collider，再改参数，希望另一侧能同步生成
                // - 但如果你不希望同步阶段“自动添加组件”，可以把这里改成 GetComponent 并在 null 时跳过
                var leftCol = GetOrAddCapsule(leftT);
                var rightCol = GetOrAddCapsule(rightT);

                var curL = ColliderSnapshot.From(leftCol);
                var curR = ColliderSnapshot.From(rightCol);

                if (!lastSnapshots.TryGetValue(pair.left, out var prevL) ||
                    !lastSnapshots.TryGetValue(pair.right, out var prevR))
                {
                    lastSnapshots[pair.left] = curL;
                    lastSnapshots[pair.right] = curR;
                    continue;
                }

                var lChanged = !curL.Equals(prevL);
                var rChanged = !curR.Equals(prevR);

                if (!lChanged && !rChanged)
                    continue;

                isApplying = true;
                try
                {
                    if (lChanged && !rChanged)
                    {
                        MirrorCopy(source: leftCol, dest: rightCol);
                    }
                    else if (rChanged && !lChanged)
                    {
                        MirrorCopy(source: rightCol, dest: leftCol);
                    }
                    else
                    {
                        // 两边同时变：左优先（避免焦点判定复杂化）
                        MirrorCopy(source: leftCol, dest: rightCol);
                    }
                }
                finally
                {
                    isApplying = false;
                }

                lastSnapshots[pair.left] = ColliderSnapshot.From(leftCol);
                lastSnapshots[pair.right] = ColliderSnapshot.From(rightCol);
            }
        }

        // MirrorCopy：把 source 的参数同步到 dest，其中 center.x 做镜像
        private void MirrorCopy(CapsuleCollider source, CapsuleCollider dest)
        {
            Undo.RecordObject(dest, "Mirror CapsuleCollider");

            dest.height = Mathf.Max(2f * FixedRadius, source.height);
            dest.center = MirrorCenterX(source.center);

            dest.direction = FixedDirection;
            dest.radius = lockRadiusAndDirection ? FixedRadius : source.radius;

            dest.height = Mathf.Max(dest.height, 2f * dest.radius);

            EditorUtility.SetDirty(dest);
        }

        // -----------------------------
        // 创建/更新 Collider
        // -----------------------------

        private void CreateOrUpdateCapsule(Transform bone, Vector3 center, float height)
        {
            var col = GetOrAddCapsule(bone);

            Undo.RecordObject(col, "Update CapsuleCollider");

            col.center = center;
            col.direction = FixedDirection;

            col.radius = lockRadiusAndDirection ? FixedRadius : col.radius;
            col.height = Mathf.Max(height, 2f * col.radius);

            EditorUtility.SetDirty(col);
        }

        private CapsuleCollider GetOrAddCapsule(Transform bone)
        {
            var col = bone.GetComponent<CapsuleCollider>();
            if (col != null)
                return col;

            col = Undo.AddComponent<CapsuleCollider>(bone.gameObject);

            col.direction = FixedDirection;
            col.radius = FixedRadius;
            col.height = 2f * FixedRadius;

            EditorUtility.SetDirty(col);
            return col;
        }

        // -----------------------------
        // 创建/更新 BodyTag
        // -----------------------------

        private void CreateOrUpdateBodyTag(Transform bone, LimbType limbType)
        {
            var tag = bone.GetComponent<BodyTag>();

            if (tag == null)
            {
                tag = Undo.AddComponent<BodyTag>(bone.gameObject);
            }
            else
            {
                Undo.RecordObject(tag, "Update BodyTag");
            }

            tag.LimbType = limbType;

            EditorUtility.SetDirty(tag);
        }

        // -----------------------------
        // 骨骼缓存
        // -----------------------------

        private void RebuildBoneCache()
        {
            boneMap.Clear();

            if (skeletonRoot == null)
                return;

            var all = skeletonRoot.GetComponentsInChildren<Transform>(true);
            foreach (var t in all)
            {
                if (!boneMap.ContainsKey(t.name))
                    boneMap.Add(t.name, t);
            }
        }

        private Transform GetBone(string boneName)
        {
            if (string.IsNullOrEmpty(boneName))
                return null;

            if (boneMap.TryGetValue(boneName, out var t) && t != null)
                return t;

            RebuildBoneCache();
            boneMap.TryGetValue(boneName, out t);
            return t;
        }

        // -----------------------------
        // 自动拟合：估算骨骼段长度
        // -----------------------------

        private AutoCapsule ComputeAutoCapsule(Transform bone, float radius)
        {
            Transform bestChild = null;
            float bestDist = 0f;

            for (int i = 0; i < bone.childCount; i++)
            {
                var child = bone.GetChild(i);

                var childLocal = bone.InverseTransformPoint(child.position);

                float distCandidate = Mathf.Abs(childLocal.x);
                if (distCandidate < 1e-4f)
                    distCandidate = childLocal.magnitude;

                if (distCandidate > bestDist)
                {
                    bestDist = distCandidate;
                    bestChild = child;
                }
            }

            float length = bestChild != null ? bestDist : 0.12f;

            float height = Mathf.Max(length + 2f * radius, 2f * radius);

            var center = new Vector3(length * 0.5f, 0f, 0f);

            return new AutoCapsule(center, height);
        }

        private static Vector3 MirrorCenterX(Vector3 c)
        {
            return new Vector3(-c.x, c.y, c.z);
        }

        private void RefreshAllSnapshots()
        {
            lastSnapshots.Clear();

            foreach (var pair in PairedBones)
            {
                var l = GetBone(pair.left);
                var r = GetBone(pair.right);
                if (l == null || r == null)
                    continue;

                var lc = l.GetComponent<CapsuleCollider>();
                var rc = r.GetComponent<CapsuleCollider>();
                if (lc == null || rc == null)
                    continue;

                lastSnapshots[pair.left] = ColliderSnapshot.From(lc);
                lastSnapshots[pair.right] = ColliderSnapshot.From(rc);
            }
        }

        // -----------------------------
        // 小结构体
        // -----------------------------

        private readonly struct BonePair
        {
            public readonly string left;
            public readonly string right;

            public BonePair(string left, string right)
            {
                this.left = left;
                this.right = right;
            }
        }

        private readonly struct AutoCapsule
        {
            public readonly Vector3 center;
            public readonly float height;

            public AutoCapsule(Vector3 center, float height)
            {
                this.center = center;
                this.height = height;
            }
        }

        private readonly struct ColliderSnapshot
        {
            public readonly Vector3 center;
            public readonly float height;
            public readonly float radius;
            public readonly int direction;

            private ColliderSnapshot(Vector3 center, float height, float radius, int direction)
            {
                this.center = center;
                this.height = height;
                this.radius = radius;
                this.direction = direction;
            }

            public static ColliderSnapshot From(CapsuleCollider col)
            {
                return new ColliderSnapshot(col.center, col.height, col.radius, col.direction);
            }

            public bool Equals(ColliderSnapshot other)
            {
                return center == other.center
                       && Mathf.Approximately(height, other.height)
                       && Mathf.Approximately(radius, other.radius)
                       && direction == other.direction;
            }
        }
    }
}
#endif