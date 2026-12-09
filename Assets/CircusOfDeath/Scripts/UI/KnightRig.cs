using UnityEngine;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 기사 몸 그림 위에 겹치는 "총을 쥔 손"(prop_gun_hand.png) 레이어의 위치 값.
    /// 기사 그림 영역(420x500)을 0~1로 본 좌표이며 왼쪽 위가 (0,0).
    /// 몸 그림이 바뀌면 이 값만 고치면 된다. (Claude Code가 스크린샷을 보며 맞추는 곳)
    /// </summary>
    public static class KnightRig
    {
        /// <summary>손(총 손잡이) 중심 위치. 0~1, 왼쪽 위 기준.</summary>
        public static float HandX = 0.66f;
        public static float HandY = 0.26f;

        /// <summary>손+총 그림의 가로 크기 (기사 영역 가로 대비 비율).</summary>
        public static float Width = 0.46f;

        /// <summary>회전 각도(도). +면 반시계. 총구가 투구 옆머리를 향하도록.</summary>
        public static float Angle = -8f;

        /// <summary>그림 안에서 손 위치 (회전 중심). 0~1, 왼쪽 아래 기준 = Unity pivot.</summary>
        public static Vector2 Pivot = new Vector2(0.72f, 0.42f);

        /// <summary>좌우 반전 (그림의 총구가 오른쪽을 보고 있으면 true).</summary>
        public static bool FlipX = false;

        /// <summary>긴장할 때 손이 추가로 떨리는 각도(도).</summary>
        public static float ShakeDegrees = 2.5f;
    }
}
