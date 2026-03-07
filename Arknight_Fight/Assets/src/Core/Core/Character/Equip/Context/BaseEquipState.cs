namespace Core.Core.Equip.Context
{
    public enum EquipPrepareWindowKey : byte
    {
        None = 0,
        Prepare1 = 1,
        Prepare2 = 2,
        Prepare3 = 3,
        Prepare4 = 4,
        GuardPrepare1 = 5,
    }

    public enum EquipAttackWindowKey : byte
    {
        None = 0,
        LightAttack1 = 1,
        LightAttack2 = 2,
        LightAttack3 = 3,
        LightAttack4 = 4,
        HeavyAttack1 = 5,
        HeavyAttack2 = 6,
        HeavyAttack3 = 7,
        HeavyAttack4 = 8,
        CounterAttack1 = 9,
        BlockPush = 10,
    }

    public struct NormalizedTimeWindow
    {
        public float StartNormalized;
        public float EndNormalized;

        public bool IsValid()
        {
            return EndNormalized > StartNormalized;
        }

        public bool Contains(float normalizedTime)
        {
            return normalizedTime >= StartNormalized && normalizedTime <= EndNormalized;
        }
    }

    public struct EquipPrepareTimingWindow
    {
        public NormalizedTimeWindow InputWindow;
        public float AnimationEndNormalized;
    }

    public struct EquipAttackTimingWindow
    {
        public NormalizedTimeWindow StartupInputWindow;
        public NormalizedTimeWindow RecoveryInputWindow;
        public NormalizedTimeWindow HitActiveWindow;
        public float AnimationEndNormalized;

        public bool IsInInputWindow(float normalizedTime)
        {
            bool inStartup = StartupInputWindow.IsValid() && StartupInputWindow.Contains(normalizedTime);
            bool inRecovery = RecoveryInputWindow.IsValid() && RecoveryInputWindow.Contains(normalizedTime);
            return inStartup || inRecovery;
        }
    }

    public struct BaseEquipState
    {
        public float Prepare1InputWindowStartNormalized;
        public float Prepare1InputWindowEndNormalized;
        public float Prepare1AnimationEndNormalized;

        public float Prepare2InputWindowStartNormalized;
        public float Prepare2InputWindowEndNormalized;
        public float Prepare2AnimationEndNormalized;

        public float Prepare3InputWindowStartNormalized;
        public float Prepare3InputWindowEndNormalized;
        public float Prepare3AnimationEndNormalized;

        public float Prepare4InputWindowStartNormalized;
        public float Prepare4InputWindowEndNormalized;
        public float Prepare4AnimationEndNormalized;

        public float GuardPrepare1InputWindowStartNormalized;
        public float GuardPrepare1InputWindowEndNormalized;
        public float GuardPrepare1AnimationEndNormalized;

        public float LightAttack1StartupInputWindowStartNormalized;
        public float LightAttack1StartupInputWindowEndNormalized;
        public float LightAttack1RecoveryInputWindowStartNormalized;
        public float LightAttack1RecoveryInputWindowEndNormalized;
        public float LightAttack1HitActiveWindowStartNormalized;
        public float LightAttack1HitActiveWindowEndNormalized;
        public float LightAttack1AnimationEndNormalized;

        public float LightAttack2StartupInputWindowStartNormalized;
        public float LightAttack2StartupInputWindowEndNormalized;
        public float LightAttack2RecoveryInputWindowStartNormalized;
        public float LightAttack2RecoveryInputWindowEndNormalized;
        public float LightAttack2HitActiveWindowStartNormalized;
        public float LightAttack2HitActiveWindowEndNormalized;
        public float LightAttack2AnimationEndNormalized;

        public float LightAttack3StartupInputWindowStartNormalized;
        public float LightAttack3StartupInputWindowEndNormalized;
        public float LightAttack3RecoveryInputWindowStartNormalized;
        public float LightAttack3RecoveryInputWindowEndNormalized;
        public float LightAttack3HitActiveWindowStartNormalized;
        public float LightAttack3HitActiveWindowEndNormalized;
        public float LightAttack3AnimationEndNormalized;

        public float LightAttack4StartupInputWindowStartNormalized;
        public float LightAttack4StartupInputWindowEndNormalized;
        public float LightAttack4RecoveryInputWindowStartNormalized;
        public float LightAttack4RecoveryInputWindowEndNormalized;
        public float LightAttack4HitActiveWindowStartNormalized;
        public float LightAttack4HitActiveWindowEndNormalized;
        public float LightAttack4AnimationEndNormalized;

        public float HeavyAttack1StartupInputWindowStartNormalized;
        public float HeavyAttack1StartupInputWindowEndNormalized;
        public float HeavyAttack1RecoveryInputWindowStartNormalized;
        public float HeavyAttack1RecoveryInputWindowEndNormalized;
        public float HeavyAttack1HitActiveWindowStartNormalized;
        public float HeavyAttack1HitActiveWindowEndNormalized;
        public float HeavyAttack1AnimationEndNormalized;

        public float HeavyAttack2StartupInputWindowStartNormalized;
        public float HeavyAttack2StartupInputWindowEndNormalized;
        public float HeavyAttack2RecoveryInputWindowStartNormalized;
        public float HeavyAttack2RecoveryInputWindowEndNormalized;
        public float HeavyAttack2HitActiveWindowStartNormalized;
        public float HeavyAttack2HitActiveWindowEndNormalized;
        public float HeavyAttack2AnimationEndNormalized;

        public float HeavyAttack3StartupInputWindowStartNormalized;
        public float HeavyAttack3StartupInputWindowEndNormalized;
        public float HeavyAttack3RecoveryInputWindowStartNormalized;
        public float HeavyAttack3RecoveryInputWindowEndNormalized;
        public float HeavyAttack3HitActiveWindowStartNormalized;
        public float HeavyAttack3HitActiveWindowEndNormalized;
        public float HeavyAttack3AnimationEndNormalized;

        public float HeavyAttack4StartupInputWindowStartNormalized;
        public float HeavyAttack4StartupInputWindowEndNormalized;
        public float HeavyAttack4RecoveryInputWindowStartNormalized;
        public float HeavyAttack4RecoveryInputWindowEndNormalized;
        public float HeavyAttack4HitActiveWindowStartNormalized;
        public float HeavyAttack4HitActiveWindowEndNormalized;
        public float HeavyAttack4AnimationEndNormalized;

        public float CounterAttack1StartupInputWindowStartNormalized;
        public float CounterAttack1StartupInputWindowEndNormalized;
        public float CounterAttack1RecoveryInputWindowStartNormalized;
        public float CounterAttack1RecoveryInputWindowEndNormalized;
        public float CounterAttack1HitActiveWindowStartNormalized;
        public float CounterAttack1HitActiveWindowEndNormalized;
        public float CounterAttack1AnimationEndNormalized;

        public float CounterAttack2StartupInputWindowStartNormalized;
        public float CounterAttack2StartupInputWindowEndNormalized;
        public float CounterAttack2RecoveryInputWindowStartNormalized;
        public float CounterAttack2RecoveryInputWindowEndNormalized;
        public float CounterAttack2HitActiveWindowStartNormalized;
        public float CounterAttack2HitActiveWindowEndNormalized;
        public float CounterAttack2AnimationEndNormalized;

        public bool TryGetPrepareTimingWindow(EquipPrepareWindowKey key, out EquipPrepareTimingWindow window)
        {
            window = default;
            switch (key)
            {
                case EquipPrepareWindowKey.Prepare1:
                    FillPrepareWindow(ref window,
                        Prepare1InputWindowStartNormalized,
                        Prepare1InputWindowEndNormalized,
                        Prepare1AnimationEndNormalized);
                    break;
                case EquipPrepareWindowKey.Prepare2:
                    FillPrepareWindow(ref window,
                        Prepare2InputWindowStartNormalized,
                        Prepare2InputWindowEndNormalized,
                        Prepare2AnimationEndNormalized);
                    break;
                case EquipPrepareWindowKey.Prepare3:
                    FillPrepareWindow(ref window,
                        Prepare3InputWindowStartNormalized,
                        Prepare3InputWindowEndNormalized,
                        Prepare3AnimationEndNormalized);
                    break;
                case EquipPrepareWindowKey.Prepare4:
                    FillPrepareWindow(ref window,
                        Prepare4InputWindowStartNormalized,
                        Prepare4InputWindowEndNormalized,
                        Prepare4AnimationEndNormalized);
                    break;
                case EquipPrepareWindowKey.GuardPrepare1:
                    FillPrepareWindow(ref window,
                        GuardPrepare1InputWindowStartNormalized,
                        GuardPrepare1InputWindowEndNormalized,
                        GuardPrepare1AnimationEndNormalized);
                    break;
                default:
                    return false;
            }

            return window.AnimationEndNormalized > 0f;
        }

        public bool TryGetPrepareWindow(EquipPrepareWindowKey key, out float inputOpen, out float inputClose, out float end)
        {
            inputOpen = 0f;
            inputClose = 0f;
            end = 0f;

            if (!TryGetPrepareTimingWindow(key, out var window))
            {
                return false;
            }

            inputOpen = window.InputWindow.StartNormalized;
            inputClose = window.InputWindow.EndNormalized;
            end = window.AnimationEndNormalized;
            return true;
        }

        public bool TryGetAttackWindow(EquipAttackWindowKey key, out EquipAttackTimingWindow window)
        {
            window = default;
            switch (key)
            {
                case EquipAttackWindowKey.LightAttack1:
                    FillAttackWindow(ref window,
                        LightAttack1StartupInputWindowStartNormalized,
                        LightAttack1StartupInputWindowEndNormalized,
                        LightAttack1RecoveryInputWindowStartNormalized,
                        LightAttack1RecoveryInputWindowEndNormalized,
                        LightAttack1HitActiveWindowStartNormalized,
                        LightAttack1HitActiveWindowEndNormalized,
                        LightAttack1AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.LightAttack2:
                    FillAttackWindow(ref window,
                        LightAttack2StartupInputWindowStartNormalized,
                        LightAttack2StartupInputWindowEndNormalized,
                        LightAttack2RecoveryInputWindowStartNormalized,
                        LightAttack2RecoveryInputWindowEndNormalized,
                        LightAttack2HitActiveWindowStartNormalized,
                        LightAttack2HitActiveWindowEndNormalized,
                        LightAttack2AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.LightAttack3:
                    FillAttackWindow(ref window,
                        LightAttack3StartupInputWindowStartNormalized,
                        LightAttack3StartupInputWindowEndNormalized,
                        LightAttack3RecoveryInputWindowStartNormalized,
                        LightAttack3RecoveryInputWindowEndNormalized,
                        LightAttack3HitActiveWindowStartNormalized,
                        LightAttack3HitActiveWindowEndNormalized,
                        LightAttack3AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.LightAttack4:
                    FillAttackWindow(ref window,
                        LightAttack4StartupInputWindowStartNormalized,
                        LightAttack4StartupInputWindowEndNormalized,
                        LightAttack4RecoveryInputWindowStartNormalized,
                        LightAttack4RecoveryInputWindowEndNormalized,
                        LightAttack4HitActiveWindowStartNormalized,
                        LightAttack4HitActiveWindowEndNormalized,
                        LightAttack4AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.HeavyAttack1:
                    FillAttackWindow(ref window,
                        HeavyAttack1StartupInputWindowStartNormalized,
                        HeavyAttack1StartupInputWindowEndNormalized,
                        HeavyAttack1RecoveryInputWindowStartNormalized,
                        HeavyAttack1RecoveryInputWindowEndNormalized,
                        HeavyAttack1HitActiveWindowStartNormalized,
                        HeavyAttack1HitActiveWindowEndNormalized,
                        HeavyAttack1AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.HeavyAttack2:
                    FillAttackWindow(ref window,
                        HeavyAttack2StartupInputWindowStartNormalized,
                        HeavyAttack2StartupInputWindowEndNormalized,
                        HeavyAttack2RecoveryInputWindowStartNormalized,
                        HeavyAttack2RecoveryInputWindowEndNormalized,
                        HeavyAttack2HitActiveWindowStartNormalized,
                        HeavyAttack2HitActiveWindowEndNormalized,
                        HeavyAttack2AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.HeavyAttack3:
                    FillAttackWindow(ref window,
                        HeavyAttack3StartupInputWindowStartNormalized,
                        HeavyAttack3StartupInputWindowEndNormalized,
                        HeavyAttack3RecoveryInputWindowStartNormalized,
                        HeavyAttack3RecoveryInputWindowEndNormalized,
                        HeavyAttack3HitActiveWindowStartNormalized,
                        HeavyAttack3HitActiveWindowEndNormalized,
                        HeavyAttack3AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.HeavyAttack4:
                    FillAttackWindow(ref window,
                        HeavyAttack4StartupInputWindowStartNormalized,
                        HeavyAttack4StartupInputWindowEndNormalized,
                        HeavyAttack4RecoveryInputWindowStartNormalized,
                        HeavyAttack4RecoveryInputWindowEndNormalized,
                        HeavyAttack4HitActiveWindowStartNormalized,
                        HeavyAttack4HitActiveWindowEndNormalized,
                        HeavyAttack4AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.CounterAttack1:
                    FillAttackWindow(ref window,
                        CounterAttack1StartupInputWindowStartNormalized,
                        CounterAttack1StartupInputWindowEndNormalized,
                        CounterAttack1RecoveryInputWindowStartNormalized,
                        CounterAttack1RecoveryInputWindowEndNormalized,
                        CounterAttack1HitActiveWindowStartNormalized,
                        CounterAttack1HitActiveWindowEndNormalized,
                        CounterAttack1AnimationEndNormalized);
                    break;
                case EquipAttackWindowKey.BlockPush:
                    FillAttackWindow(ref window,
                        CounterAttack2StartupInputWindowStartNormalized,
                        CounterAttack2StartupInputWindowEndNormalized,
                        CounterAttack2RecoveryInputWindowStartNormalized,
                        CounterAttack2RecoveryInputWindowEndNormalized,
                        CounterAttack2HitActiveWindowStartNormalized,
                        CounterAttack2HitActiveWindowEndNormalized,
                        CounterAttack2AnimationEndNormalized);
                    break;
                default:
                    return false;
            }

            return window.AnimationEndNormalized > 0f;
        }

        public bool TryGetAttackHitWindow(EquipAttackWindowKey key, out float start, out float end)
        {
            start = 0f;
            end = 0f;
            if (!TryGetAttackWindow(key, out var window))
            {
                return false;
            }

            start = window.HitActiveWindow.StartNormalized;
            end = window.HitActiveWindow.EndNormalized;
            return end > start;
        }

        private static void FillPrepareWindow(ref EquipPrepareTimingWindow window, float inputStart, float inputEnd, float animationEnd)
        {
            window.InputWindow.StartNormalized = inputStart;
            window.InputWindow.EndNormalized = inputEnd;
            window.AnimationEndNormalized = animationEnd;
        }

        private static void FillAttackWindow(
            ref EquipAttackTimingWindow window,
            float startupInputStart,
            float startupInputEnd,
            float recoveryInputStart,
            float recoveryInputEnd,
            float hitActiveStart,
            float hitActiveEnd,
            float animationEnd)
        {
            window.StartupInputWindow.StartNormalized = startupInputStart;
            window.StartupInputWindow.EndNormalized = startupInputEnd;

            window.RecoveryInputWindow.StartNormalized = recoveryInputStart;
            window.RecoveryInputWindow.EndNormalized = recoveryInputEnd;

            window.HitActiveWindow.StartNormalized = hitActiveStart;
            window.HitActiveWindow.EndNormalized = hitActiveEnd;

            window.AnimationEndNormalized = animationEnd;
        }
    }
}
