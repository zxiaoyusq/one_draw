using UnityEngine;

namespace OneStrokeDemon
{
    // 单次玩家笔迹的数据快照，保存原始采样点、简化点和笔迹长度。
    public sealed class RuneStroke
    {
        public RuneStroke(Vector3[] rawPoints, Vector3[] points, float length)
        {
            // 构造时兜底为空数组，避免后续绘符逻辑反复做空引用判断。
            RawPoints = rawPoints ?? new Vector3[0];
            Points = points ?? new Vector3[0];
            Length = Mathf.Max(0f, length);
        }

        public Vector3[] RawPoints { get; }
        public Vector3[] Points { get; }
        public float Length { get; }
    }
}
