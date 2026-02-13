using Core.Core.StatModifier.Context;
using Core.Core.StatModifier.Modifier;
using NUnit.Framework;

namespace Test.StatModifier
{
    public class ContextTests
    {
        private struct SampleStat
        {
            public float Attack;
            public float Health;
            public float MaxHp;
        }

        private class AddFlatModifier : StatModifier<SampleStat>
        {
            private readonly float delta;
            public AddFlatModifier(float delta, string source = "Test")
            {
                this.delta = delta;
                Source = source;
            }

            public override Op Op => Op.AddFlat;
            public override string Source { get; }
            public override ICondition<SampleStat> Condition => null;

            public override void Apply(in SampleStat originState, ref SampleStat stat)
            {
                stat.Attack += delta;
            }
        }

        private class AddPctModifier : StatModifier<SampleStat>
        {
            private readonly float pct;
            public AddPctModifier(float pct, string source = "Test")
            {
                this.pct = pct;
                Source = source;
            }

            public override Op Op => Op.AddPct;
            public override string Source { get; }
            public override ICondition<SampleStat>? Condition => null;

            public override void Apply(in SampleStat originState, ref SampleStat stat)
            {
                stat.Attack += originState.Attack * pct;
            }
        }

        private class MulPctModifier : StatModifier<SampleStat>
        {
            private readonly float pct;
            public MulPctModifier(float pct, string source = "Test")
            {
                this.pct = pct;
                Source = source;
            }

            public override Op Op => Op.MulPct;
            public override string Source { get; }
            public override ICondition<SampleStat>? Condition => null;

            public override void Apply(in SampleStat originState, ref SampleStat stat)
            {
                stat.Attack *= 1 + pct;
            }
        }

        private class LowHpCondition : ICondition<SampleStat>
        {
            private readonly float threshold;
            public LowHpCondition(float threshold)
            {
                threshold = System.Math.Clamp(threshold, 0f, 1f);
                this.threshold = threshold;
            }

            public bool IsMet(in SampleStat stat)
            {
                if (stat.MaxHp <= 0) return false;
                return stat.Health / stat.MaxHp <= threshold;
            }
        }

        private class ConditionalFlat : StatModifier<SampleStat>
        {
            private readonly float delta;
            private readonly ICondition<SampleStat> condition;

            public ConditionalFlat(float delta, ICondition<SampleStat> condition, string source = "Test")
            {
                this.delta = delta;
                this.condition = condition;
                Source = source;
            }

            public override Op Op => Op.AddFlat;
            public override string Source { get; }
            public override ICondition<SampleStat>? Condition => condition;

            public override void Apply(in SampleStat originState, ref SampleStat stat)
            {
                stat.Attack += delta;
            }
        }

        [Test]
        public void ApplyOrder_AddFlat_AddPct_MulPct()
        {
            var ctx = new Context<SampleStat>(new SampleStat { Attack = 10f, MaxHp = 100, Health = 100 });
            ctx.InjectModifier(new AddFlatModifier(5f));
            ctx.InjectModifier(new AddPctModifier(0.1f)); // +10% of base (10) => +1
            ctx.InjectModifier(new MulPctModifier(0.2f)); // *1.2

            var final = ctx.GetFinal();

            Assert.AreEqual(19.2f, final.Attack, 0.001f);
            Assert.IsFalse(ctx.Dirty);
            Assert.AreEqual(3u, ctx.Version);
        }

        [Test]
        public void Condition_RuntimeControlsActivation()
        {
            var ctx = new Context<SampleStat>(new SampleStat { Attack = 10f, MaxHp = 100, Health = 100 });
            ctx.InjectModifier(new ConditionalFlat(5f, new LowHpCondition(0.5f)));

            var finalFull = ctx.GetFinal();
            Assert.AreEqual(10f, finalFull.Attack, 0.001f);

            ctx.MarkDirty("LowHpCheck");
            // 注：为演示条件，这里直接修改 BaseStat 再 MarkDirty。
            ctx.SetBaseStat(new SampleStat { Attack = 10f, Health = 40f, MaxHp = 100f }, "LowHp");
            var finalLow = ctx.GetFinal();
            Assert.AreEqual(15f, finalLow.Attack, 0.001f);
        }
    }
}
