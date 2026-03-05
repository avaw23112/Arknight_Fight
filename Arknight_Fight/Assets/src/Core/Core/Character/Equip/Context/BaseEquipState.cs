namespace Core.Core.Equip.Context
{
    public enum EquipPrepareWindowKey : byte
    {
        None = 0,
        Prepare1 = 1,
        Prepare2 = 2,
        GuardPrepare1 = 3,
    }

    public enum EquipAttackWindowKey : byte
    {
        None = 0,
        LightAttack1 = 1,
        LightAttack2 = 2,
        LightAttack3 = 3,
        HeavyAttack1 = 4,
        HeavyAttack2 = 5,
        GuardLightAttack1 = 6,
        GuardLightAttack2 = 7,
    }

    public struct EquipActionWindow
    {
        public float InputOpenNormalized;
        public float InputCloseNormalized;
        public float HitOpenNormalized;
        public float HitCloseNormalized;
        public float EndNormalized;
    }

    public struct BaseEquipState
    {
        public float Prepare1InputOpenNormalized;
        public float Prepare1InputCloseNormalized;
        public float Prepare1EndNormalized;

        public float Prepare2InputOpenNormalized;
        public float Prepare2InputCloseNormalized;
        public float Prepare2EndNormalized;

        public float GuardPrepare1InputOpenNormalized;
        public float GuardPrepare1InputCloseNormalized;
        public float GuardPrepare1EndNormalized;

        public float LightAttack1InputOpenNormalized;
        public float LightAttack1InputCloseNormalized;
        public float LightAttack1HitOpenNormalized;
        public float LightAttack1HitCloseNormalized;
        public float LightAttack1EndNormalized;

        public float LightAttack2InputOpenNormalized;
        public float LightAttack2InputCloseNormalized;
        public float LightAttack2HitOpenNormalized;
        public float LightAttack2HitCloseNormalized;
        public float LightAttack2EndNormalized;

        public float LightAttack3InputOpenNormalized;
        public float LightAttack3InputCloseNormalized;
        public float LightAttack3HitOpenNormalized;
        public float LightAttack3HitCloseNormalized;
        public float LightAttack3EndNormalized;

        public float HeavyAttack1InputOpenNormalized;
        public float HeavyAttack1InputCloseNormalized;
        public float HeavyAttack1HitOpenNormalized;
        public float HeavyAttack1HitCloseNormalized;
        public float HeavyAttack1EndNormalized;

        public float HeavyAttack2InputOpenNormalized;
        public float HeavyAttack2InputCloseNormalized;
        public float HeavyAttack2HitOpenNormalized;
        public float HeavyAttack2HitCloseNormalized;
        public float HeavyAttack2EndNormalized;

        public float GuardLightAttack1InputOpenNormalized;
        public float GuardLightAttack1InputCloseNormalized;
        public float GuardLightAttack1HitOpenNormalized;
        public float GuardLightAttack1HitCloseNormalized;
        public float GuardLightAttack1EndNormalized;

        public float GuardLightAttack2InputOpenNormalized;
        public float GuardLightAttack2InputCloseNormalized;
        public float GuardLightAttack2HitOpenNormalized;
        public float GuardLightAttack2HitCloseNormalized;
        public float GuardLightAttack2EndNormalized;

        public bool TryGetPrepareWindow(EquipPrepareWindowKey key, out float inputOpen, out float inputClose, out float end)
        {
            inputOpen = 0f;
            inputClose = 0f;
            end = 0f;

            switch (key)
            {
                case EquipPrepareWindowKey.Prepare1:
                    inputOpen = Prepare1InputOpenNormalized;
                    inputClose = Prepare1InputCloseNormalized;
                    end = Prepare1EndNormalized;
                    break;
                case EquipPrepareWindowKey.Prepare2:
                    inputOpen = Prepare2InputOpenNormalized;
                    inputClose = Prepare2InputCloseNormalized;
                    end = Prepare2EndNormalized;
                    break;
                case EquipPrepareWindowKey.GuardPrepare1:
                    inputOpen = GuardPrepare1InputOpenNormalized;
                    inputClose = GuardPrepare1InputCloseNormalized;
                    end = GuardPrepare1EndNormalized;
                    break;
                default:
                    return false;
            }

            return end > 0f;
        }

        public bool TryGetAttackWindow(EquipAttackWindowKey key, out EquipActionWindow window)
        {
            window = default;

            switch (key)
            {
                case EquipAttackWindowKey.LightAttack1:
                    window.InputOpenNormalized = LightAttack1InputOpenNormalized;
                    window.InputCloseNormalized = LightAttack1InputCloseNormalized;
                    window.HitOpenNormalized = LightAttack1HitOpenNormalized;
                    window.HitCloseNormalized = LightAttack1HitCloseNormalized;
                    window.EndNormalized = LightAttack1EndNormalized;
                    break;
                case EquipAttackWindowKey.LightAttack2:
                    window.InputOpenNormalized = LightAttack2InputOpenNormalized;
                    window.InputCloseNormalized = LightAttack2InputCloseNormalized;
                    window.HitOpenNormalized = LightAttack2HitOpenNormalized;
                    window.HitCloseNormalized = LightAttack2HitCloseNormalized;
                    window.EndNormalized = LightAttack2EndNormalized;
                    break;
                case EquipAttackWindowKey.LightAttack3:
                    window.InputOpenNormalized = LightAttack3InputOpenNormalized;
                    window.InputCloseNormalized = LightAttack3InputCloseNormalized;
                    window.HitOpenNormalized = LightAttack3HitOpenNormalized;
                    window.HitCloseNormalized = LightAttack3HitCloseNormalized;
                    window.EndNormalized = LightAttack3EndNormalized;
                    break;
                case EquipAttackWindowKey.HeavyAttack1:
                    window.InputOpenNormalized = HeavyAttack1InputOpenNormalized;
                    window.InputCloseNormalized = HeavyAttack1InputCloseNormalized;
                    window.HitOpenNormalized = HeavyAttack1HitOpenNormalized;
                    window.HitCloseNormalized = HeavyAttack1HitCloseNormalized;
                    window.EndNormalized = HeavyAttack1EndNormalized;
                    break;
                case EquipAttackWindowKey.HeavyAttack2:
                    window.InputOpenNormalized = HeavyAttack2InputOpenNormalized;
                    window.InputCloseNormalized = HeavyAttack2InputCloseNormalized;
                    window.HitOpenNormalized = HeavyAttack2HitOpenNormalized;
                    window.HitCloseNormalized = HeavyAttack2HitCloseNormalized;
                    window.EndNormalized = HeavyAttack2EndNormalized;
                    break;
                case EquipAttackWindowKey.GuardLightAttack1:
                    window.InputOpenNormalized = GuardLightAttack1InputOpenNormalized;
                    window.InputCloseNormalized = GuardLightAttack1InputCloseNormalized;
                    window.HitOpenNormalized = GuardLightAttack1HitOpenNormalized;
                    window.HitCloseNormalized = GuardLightAttack1HitCloseNormalized;
                    window.EndNormalized = GuardLightAttack1EndNormalized;
                    break;
                case EquipAttackWindowKey.GuardLightAttack2:
                    window.InputOpenNormalized = GuardLightAttack2InputOpenNormalized;
                    window.InputCloseNormalized = GuardLightAttack2InputCloseNormalized;
                    window.HitOpenNormalized = GuardLightAttack2HitOpenNormalized;
                    window.HitCloseNormalized = GuardLightAttack2HitCloseNormalized;
                    window.EndNormalized = GuardLightAttack2EndNormalized;
                    break;
                default:
                    return false;
            }

            return window.EndNormalized > 0f;
        }

        public bool TryGetAttackHitWindow(EquipAttackWindowKey key, out float start, out float end)
        {
            start = 0f;
            end = 0f;
            if (!TryGetAttackWindow(key, out var window))
            {
                return false;
            }

            start = window.HitOpenNormalized;
            end = window.HitCloseNormalized;
            return end > start;
        }
    }
}
