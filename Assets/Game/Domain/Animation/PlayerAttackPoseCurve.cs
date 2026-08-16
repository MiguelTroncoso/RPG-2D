using Lumbre.Game.Domain.Combat;

namespace Lumbre.Game.Domain.Animation
{
    /// <summary>
    /// Key poses for each visible attack phase of the cutout rig. Windup pulls
    /// the sword arm and torso back, Strike sweeps the sword forward and up,
    /// Impact holds the extended contact pose, Recovery eases back to neutral.
    /// </summary>
    public static class PlayerAttackPoseCurve
    {
        private static readonly PlayerBodyPose Windup = new PlayerBodyPose(
            torsoAngle: 7f, headAngle: 3f, armAngle: 32f, shieldAngle: -3f,
            frontLegAngle: 1.5f, backLegAngle: -1.5f, capeAngle: -5f,
            hipOffsetX: -7f, hipOffsetY: -4f, frontLegLift: 0f, backLegLift: 0f);

        private static readonly PlayerBodyPose Strike = new PlayerBodyPose(
            torsoAngle: -11f, headAngle: -4.5f, armAngle: -70f, shieldAngle: 4f,
            frontLegAngle: -2f, backLegAngle: 2f, capeAngle: 10f,
            hipOffsetX: 18f, hipOffsetY: 6f, frontLegLift: 0f, backLegLift: 0f);

        private static readonly PlayerBodyPose Impact = new PlayerBodyPose(
            torsoAngle: -13f, headAngle: -5f, armAngle: -78f, shieldAngle: 5f,
            frontLegAngle: -3f, backLegAngle: 3f, capeAngle: 15f,
            hipOffsetX: 22f, hipOffsetY: 7f, frontLegLift: 0f, backLegLift: 0f);

        /// <summary>
        /// Samples the additive attack pose for a phase at normalized progress
        /// 0..1. Returns the neutral pose for Idle so blending back is smooth.
        /// </summary>
        public static PlayerBodyPose Sample(AttackPhase phase, float progress)
        {
            var t = progress < 0f ? 0f : progress > 1f ? 1f : progress;
            switch (phase)
            {
                case AttackPhase.Windup:
                    return PlayerBodyPose.Blend(PlayerBodyPose.Neutral, Windup,
                        EaseOut(t));
                case AttackPhase.Strike:
                    return PlayerBodyPose.Blend(Windup, Strike, EaseIn(t));
                case AttackPhase.Impact:
                    return PlayerBodyPose.Blend(Strike, Impact, t);
                case AttackPhase.Recovery:
                    return PlayerBodyPose.Blend(Impact, PlayerBodyPose.Neutral,
                        EaseOut(t));
                default:
                    return PlayerBodyPose.Neutral;
            }
        }

        private static float EaseOut(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }

        private static float EaseIn(float t)
        {
            return t * t;
        }
    }
}
