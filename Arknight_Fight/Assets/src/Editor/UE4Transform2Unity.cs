// 文件名建议：UeSocketConverterWindow.cs
// 放置路径：Assets/Editor/UeSocketConverterWindow.cs
//
// 术语解释（递归到够用为止）：
// - Editor 脚本：只在 Unity 编辑器里运行的 C# 代码（不会打进最终游戏包）。
// - EditorWindow：Unity 提供的一种“自定义窗口”基类，你可以做面板/按钮/输入框。
// - Transform：Unity 里负责“位置/旋转/缩放”的组件；父子层级形成“相对关系”。
// - localPosition/localRotation：相对父节点（Parent）的局部坐标；父节点动，子节点跟着动。
// - Quaternion（四元数）：Unity 内部表示旋转的方式，比欧拉角稳定，不容易被“旋转顺序”坑。
// - 欧拉角（Euler）：用 XYZ 三个角度描述旋转；不同引擎/不同顺序会导致结果完全不一样（你现在就是这个坑）。

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public sealed class UeSocketConverterWindow : EditorWindow
{
    // -----------------------------
    // 旋转顺序（你可以切换试哪个和你当前 FBX 导入结果最贴合）
    // -----------------------------
    private enum UeRotOrder
    {
        // UE Rotator 常见命名：Yaw(Z), Pitch(Y), Roll(X)
        // 注意：Quaternion 相乘是有顺序的，qTotal = qA * qB 表示“先应用 qB，再应用 qA”。
        Yaw_Pitch_Roll, // Z -> Y -> X
        Pitch_Yaw_Roll, // Y -> Z -> X
        Roll_Pitch_Yaw, // X -> Y -> Z
        Yaw_Roll_Pitch, // Z -> X -> Y
        Pitch_Roll_Yaw, // Y -> X -> Z
        Roll_Yaw_Pitch  // X -> Z -> Y
    }

    // -----------------------------
    // UI：目标对象
    // -----------------------------
    private Transform _target;
    // _target：
    // - 你要被设置 Transform 的对象（通常是你在 hand_r 下创建的“插槽空物体”）。
    // - 我们会把计算出的 localPosition/localRotation/localScale 写进去。

    private bool _applyAsLocal = true;
    // _applyAsLocal：
    // - true：把结果写到 localPosition/localRotation（推荐，因为 UE socket 本质是相对父骨骼）。
    // - false：写到 position/rotation（世界坐标）。只有在你明确知道自己要用世界坐标时才选。

    // -----------------------------
    // UI：UE4 输入（按你在 UE4 Socket 面板看到的数值填）
    // -----------------------------
    private Vector3 _ueLocationCm = new Vector3(-6.623598f, 4.201731f, -2.511951f);
    // _ueLocationCm：
    // - UE4 Socket Location，默认单位是“厘米”（cm）。
    // - UE4 坐标轴：X=前，Y=右，Z=上。
    // - Unity 坐标轴：X=右，Y=上，Z=前。
    // - 因此不能直接照抄，必须换轴+换单位。

    private float _uePitchDeg = -0.181915f;
    private float _ueYawDeg = 84.408562f;
    private float _ueRollDeg = 36.164024f;
    // _uePitchDeg/_ueYawDeg/_ueRollDeg：
    // - UE4 Rotator 的 Pitch/Yaw/Roll（单位：度）。
    // - UE4 约定（常见理解）：
    //   Yaw  绕 Z（上）旋转
    //   Pitch绕 Y（右）旋转
    //   Roll 绕 X（前）旋转
    // - 但“组合顺序”会影响最终结果，所以我们提供 RotOrder 下拉框让你切。

    private Vector3 _ueScale = Vector3.one;
    // _ueScale：
    // - UE4 Socket Scale（一般都是 1,1,1）。
    // - 缩放是无单位的比例，不需要 cm->m。
    // - 如果你 scale 全是 1，可以不用管它。

    // -----------------------------
    // UI：转换选项
    // -----------------------------
    private bool _convertCmToM = true;
    // _convertCmToM：
    // - true：把 UE 的厘米位置 * 0.01 转成米（Unity 常用尺度）。
    // - false：不做单位换算（只有在你确认 UE 那边不是厘米时才关）。

    private bool _remapAxes = true;
    // _remapAxes：
    // - true：做 UE->Unity 轴重排（X前Y右Z上 -> X右Y上Z前）。
    // - false：不换轴（只有在你已经手动换过轴时才关）。

    private UeRotOrder _rotOrder = UeRotOrder.Yaw_Pitch_Roll;

    private bool _invertPitch;
    private bool _invertYaw;
    private bool _invertRoll;
    // _invertPitch/_invertYaw/_invertRoll：
    // - 有时因为导入管线/坐标系正方向差异，旋转正负会反过来。
    // - 勾选它可以快速把某个轴的角度取反（angle *= -1）。

    private Vector3 _extraUnityEulerDeg = Vector3.zero;
    // _extraUnityEulerDeg：
    // - 额外修正角度（Unity 欧拉角，度）。
    // - 用途：当换算已经很接近，但还差一点点“握把对齐”时，用它做最终微调。
    // - 注意：这是“最后叠加”的修正，不会改变 UE->Unity 的主体转换逻辑。

    // -----------------------------
    // 输出预览（显示给你看结果）
    // -----------------------------
    private Vector3 _previewLocalPos;
    private Quaternion _previewLocalRot;
    private Vector3 _previewLocalEuler;

    [MenuItem("Tools/UE4 Socket Converter")]
    private static void Open()
    {
        // GetWindow：打开/创建一个自定义编辑器窗口
        GetWindow<UeSocketConverterWindow>("UE4 Socket Converter");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("目标对象", EditorStyles.boldLabel);
        _target = (Transform)EditorGUILayout.ObjectField(
            new GUIContent("Target Transform", "要被设置 Transform 的对象（建议选你的插槽空物体）"),
            _target,
            typeof(Transform),
            true
        );

        _applyAsLocal = EditorGUILayout.Toggle(
            new GUIContent("Apply As Local", "写入 localPosition/localRotation（推荐：UE socket 是相对父骨骼的）"),
            _applyAsLocal
        );

        EditorGUILayout.Space(8);

        EditorGUILayout.LabelField("UE4 输入（Socket 相对 hand_r 的数值）", EditorStyles.boldLabel);
        _ueLocationCm = EditorGUILayout.Vector3Field(
            new GUIContent("Location (cm)", "UE4 Socket 的 Location，单位通常是厘米"),
            _ueLocationCm
        );

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Rotation (deg)", EditorStyles.miniBoldLabel);

        _uePitchDeg = EditorGUILayout.FloatField(
            new GUIContent("Pitch", "UE4 Pitch（常见：绕 Y=右 轴旋转，单位度）"),
            _uePitchDeg
        );
        _ueYawDeg = EditorGUILayout.FloatField(
            new GUIContent("Yaw", "UE4 Yaw（常见：绕 Z=上 轴旋转，单位度）"),
            _ueYawDeg
        );
        _ueRollDeg = EditorGUILayout.FloatField(
            new GUIContent("Roll", "UE4 Roll（常见：绕 X=前 轴旋转，单位度）"),
            _ueRollDeg
        );

        _ueScale = EditorGUILayout.Vector3Field(
            new GUIContent("Scale", "UE4 Socket Scale（一般是 1,1,1）"),
            _ueScale
        );

        EditorGUILayout.Space(8);

        EditorGUILayout.LabelField("转换选项", EditorStyles.boldLabel);
        _convertCmToM = EditorGUILayout.Toggle(
            new GUIContent("cm -> m", "把 UE 的厘米换算成 Unity 常用的米（*0.01）"),
            _convertCmToM
        );
        _remapAxes = EditorGUILayout.Toggle(
            new GUIContent("Remap Axes", "UE(X前Y右Z上) -> Unity(X右Y上Z前) 的轴重排"),
            _remapAxes
        );

        _rotOrder = (UeRotOrder)EditorGUILayout.EnumPopup(
            new GUIContent("Rot Order", "旋转组合顺序（不同时可能需要换）"),
            _rotOrder
        );

        EditorGUILayout.BeginHorizontal();
        _invertPitch = EditorGUILayout.ToggleLeft(new GUIContent("Invert Pitch", "Pitch 取反"), _invertPitch, GUILayout.Width(110));
        _invertYaw = EditorGUILayout.ToggleLeft(new GUIContent("Invert Yaw", "Yaw 取反"), _invertYaw, GUILayout.Width(110));
        _invertRoll = EditorGUILayout.ToggleLeft(new GUIContent("Invert Roll", "Roll 取反"), _invertRoll, GUILayout.Width(110));
        EditorGUILayout.EndHorizontal();

        _extraUnityEulerDeg = EditorGUILayout.Vector3Field(
            new GUIContent("Extra Unity Euler", "最后叠加的 Unity 欧拉角修正（度），用于微调对齐"),
            _extraUnityEulerDeg
        );

        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("计算预览"))
        {
            ComputePreview();
            Repaint();
        }

        using (new EditorGUI.DisabledScope(_target == null))
        {
            if (GUILayout.Button("应用到目标"))
            {
                ComputePreview();
                ApplyToTarget();
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);
        DrawPreview();
    }

    private void ComputePreview()
    {
        // 1) 先计算“位置”：
        // - UE 默认 cm -> Unity m：乘 0.01
        // - UE 坐标轴重排：Unity(x,y,z) = (UE_Y, UE_Z, UE_X)
        Vector3 pos = _ueLocationCm;

        if (_remapAxes)
        {
            pos = new Vector3(pos.y, pos.z, pos.x);
        }

        if (_convertCmToM)
        {
            pos *= 0.01f;
        }

        // 2) 计算“旋转”：
        // - 先在“UE 轴定义”下组合一个四元数 qUe（用抽象 XYZ 轴来构造）
        // - 再把它做“坐标系基变换”到 Unity 轴定义下：qUnity = qBasis * qUe * qBasis^-1
        float pitch = _invertPitch ? -_uePitchDeg : _uePitchDeg;
        float yaw = _invertYaw ? -_ueYawDeg : _ueYawDeg;
        float roll = _invertRoll ? -_ueRollDeg : _ueRollDeg;

        Quaternion qUe = BuildUeQuaternion(pitch, yaw, roll, _rotOrder);

        Quaternion qUnity = qUe;
        if (_remapAxes)
        {
            // qBasis：把 UE 的轴定义旋转到 Unity 的轴定义（X->Z, Y->X, Z->Y）
            Quaternion qBasis = QuaternionFromRotationMatrix(BuildAxisRemapMatrix());
            qUnity = qBasis * qUe * Quaternion.Inverse(qBasis);
        }

        // 3) 叠加“额外修正”（Unity 欧拉）
        // - 这里用 post-multiply：表示在当前旋转基础上再追加一个局部修正
        // - 如果你希望修正是在父空间里发生，可以改成：qUnity = Quaternion.Euler(_extraUnityEulerDeg) * qUnity;
        qUnity = qUnity * Quaternion.Euler(_extraUnityEulerDeg);

        // 4) 预览输出
        _previewLocalPos = pos;
        _previewLocalRot = qUnity;
        _previewLocalEuler = qUnity.eulerAngles;
    }

    private void ApplyToTarget()
    {
        if (_target == null) return;

        // Undo.RecordObject：
        // - 把修改纳入“撤销系统”（Ctrl+Z 可撤销），这对编辑器工具是必须的习惯。
        Undo.RecordObject(_target, "Apply UE4 Socket Transform");

        if (_applyAsLocal)
        {
            // localPosition/localRotation：相对父节点的变换
            _target.localPosition = _previewLocalPos;
            _target.localRotation = _previewLocalRot;
            _target.localScale = _ueScale; // scale 一般不需要换轴；如果你 scale 非 1 且方向性很强，再单独处理
        }
        else
        {
            // 世界坐标写入：
            // - UE socket 本质是“相对 hand_r 的局部”，所以写世界坐标时必须把父节点考虑进去。
            // - 如果没有父节点，就等同于 local。
            Transform p = _target.parent;
            if (p != null)
            {
                _target.position = p.TransformPoint(_previewLocalPos);
                _target.rotation = p.rotation * _previewLocalRot;
            }
            else
            {
                _target.position = _previewLocalPos;
                _target.rotation = _previewLocalRot;
            }

            _target.localScale = _ueScale;
        }

        EditorUtility.SetDirty(_target);
    }

    private void DrawPreview()
    {
        EditorGUILayout.LabelField("预览输出（Unity 结果）", EditorStyles.boldLabel);

        EditorGUILayout.Vector3Field(
            new GUIContent("Unity Local Pos", "计算出的 Unity 局部位置（建议写入 localPosition）"),
            _previewLocalPos
        );

        EditorGUILayout.Vector3Field(
            new GUIContent("Unity Local Euler", "计算出的 Unity 欧拉角（仅用于阅读；内部真实用四元数）"),
            _previewLocalEuler
        );

        // 显示四元数的 x/y/z/w，方便你复制或做进一步调试
        Vector4 q = new Vector4(_previewLocalRot.x, _previewLocalRot.y, _previewLocalRot.z, _previewLocalRot.w);
        EditorGUILayout.Vector4Field(
            new GUIContent("Unity Quaternion", "计算出的 Unity 四元数（x,y,z,w）"),
            q
        );

        if (GUILayout.Button("复制 Unity Local Pos/Euler 到剪贴板"))
        {
            // EditorGUIUtility.systemCopyBuffer：Unity 编辑器剪贴板
            EditorGUIUtility.systemCopyBuffer =
                $"LocalPos: {_previewLocalPos}\nLocalEuler: {_previewLocalEuler}\nQuat(xyzw): {q}";
        }
    }

    private static Quaternion BuildUeQuaternion(float pitchDeg, float yawDeg, float rollDeg, UeRotOrder order)
    {
        // 在“UE 轴定义”下构造三个轴向旋转：
        // - UE X=前 -> 我们用 Vector3.right 代表“抽象 X”
        // - UE Y=右 -> 我们用 Vector3.up    代表“抽象 Y”
        // - UE Z=上 -> 我们用 Vector3.forward代表“抽象 Z”
        //
        // 重要：这里的 right/up/forward 只是“占位的 XYZ 基准轴”，
        // 后面会用 qBasis 做坐标系变换，把它映射到 Unity 的实际轴定义。

        Quaternion qYaw = Quaternion.AngleAxis(yawDeg, Vector3.forward);  // 绕抽象 Z
        Quaternion qPitch = Quaternion.AngleAxis(pitchDeg, Vector3.up);   // 绕抽象 Y
        Quaternion qRoll = Quaternion.AngleAxis(rollDeg, Vector3.right);  // 绕抽象 X

        // Quaternion 相乘顺序很关键：
        // qTotal = qA * qB 表示“先转 qB，再转 qA”。
        // 所以下面每个 case 都是“按 order 指定的顺序依次施加”。
        switch (order)
        {
            case UeRotOrder.Yaw_Pitch_Roll:  return qYaw * qPitch * qRoll;
            case UeRotOrder.Pitch_Yaw_Roll:  return qPitch * qYaw * qRoll;
            case UeRotOrder.Roll_Pitch_Yaw:  return qRoll * qPitch * qYaw;
            case UeRotOrder.Yaw_Roll_Pitch:  return qYaw * qRoll * qPitch;
            case UeRotOrder.Pitch_Roll_Yaw:  return qPitch * qRoll * qYaw;
            case UeRotOrder.Roll_Yaw_Pitch:  return qRoll * qYaw * qPitch;
            default:                         return qYaw * qPitch * qRoll;
        }
    }

    private static Matrix4x4 BuildAxisRemapMatrix()
    {
        // 构造一个“纯旋转”的轴重排矩阵 M，使得：
        // vUnity = M * vUe
        //
        // 轴映射关系（最常用的一种）：
        // UE X(前) -> Unity Z(前)
        // UE Y(右) -> Unity X(右)
        // UE Z(上) -> Unity Y(上)
        //
        // 用“列向量”表达：每一列是“UE 的某个轴，在 Unity 坐标中是什么方向”
        // col0 = UE X 在 Unity 中 = (0,0,1)
        // col1 = UE Y 在 Unity 中 = (1,0,0)
        // col2 = UE Z 在 Unity 中 = (0,1,0)
        Matrix4x4 m = Matrix4x4.identity;
        m.SetColumn(0, new Vector4(0, 0, 1, 0));
        m.SetColumn(1, new Vector4(1, 0, 0, 0));
        m.SetColumn(2, new Vector4(0, 1, 0, 0));
        m.SetColumn(3, new Vector4(0, 0, 0, 1));
        return m;
    }

    private static Quaternion QuaternionFromRotationMatrix(Matrix4x4 m)
    {
        // 从“纯旋转矩阵”提取 Quaternion。
        // 假设：m 不包含缩放/剪切（我们这里构造的确实是纯旋转）。
        float trace = m.m00 + m.m11 + m.m22;

        if (trace > 0f)
        {
            float s = Mathf.Sqrt(trace + 1f) * 2f;
            float w = 0.25f * s;
            float x = (m.m21 - m.m12) / s;
            float y = (m.m02 - m.m20) / s;
            float z = (m.m10 - m.m01) / s;
            return new Quaternion(x, y, z, w);
        }
        else if (m.m00 > m.m11 && m.m00 > m.m22)
        {
            float s = Mathf.Sqrt(1f + m.m00 - m.m11 - m.m22) * 2f;
            float w = (m.m21 - m.m12) / s;
            float x = 0.25f * s;
            float y = (m.m01 + m.m10) / s;
            float z = (m.m02 + m.m20) / s;
            return new Quaternion(x, y, z, w);
        }
        else if (m.m11 > m.m22)
        {
            float s = Mathf.Sqrt(1f + m.m11 - m.m00 - m.m22) * 2f;
            float w = (m.m02 - m.m20) / s;
            float x = (m.m01 + m.m10) / s;
            float y = 0.25f * s;
            float z = (m.m12 + m.m21) / s;
            return new Quaternion(x, y, z, w);
        }
        else
        {
            float s = Mathf.Sqrt(1f + m.m22 - m.m00 - m.m11) * 2f;
            float w = (m.m10 - m.m01) / s;
            float x = (m.m02 + m.m20) / s;
            float y = (m.m12 + m.m21) / s;
            float z = 0.25f * s;
            return new Quaternion(x, y, z, w);
        }
    }
}
#endif
