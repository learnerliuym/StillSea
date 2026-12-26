using System;

namespace StillSea
{
    // One ledger per life. SP comes only from prey, never from XP or the combo multiplier.
    public sealed class OceanGrowth
    {
        public const int Cost = 5, Limit = 10, Count = 6, Budget = 20;
        public const int Cap = Cost * Budget;
        public static readonly string[] Traits = { "速度", "力量", "生存", "防御", "耐力", "感知" };
        public static readonly string[] Forms = { "幼鲨", "少年鲨", "亚成体", "成年大白鲨", "巨型大白鲨", "远古巨鲨" };
        public static readonly float[] Lengths = { 1.65f, 2.55f, 3.65f, 5f, 6.5f, 9f };
        public static readonly int[] Thresholds = { 0, 18, 64, 164, 400, 1000 };
        public readonly struct Catch
        {
            public readonly string Name;
            public readonly int MinStage, XP;
            public readonly float SP;
            public Catch(string name, int stage, int xp, int sp)
            {
                Name = name; MinStage = stage; XP = xp; SP = sp * .25f;
            }
        }
        // Must match the mesh order inherited from Fathom.
        public static readonly Catch[] Prey = {
            new Catch("鲭鱼", 0, 2, 1), new Catch("鲱鱼", 0, 2, 1),
            new Catch("沙丁鱼", 0, 1, 1), new Catch("蓝吊", 0, 2, 1),
            new Catch("红鲷", 1, 5, 2), new Catch("蓝鳍金枪鱼", 3, 12, 4),
            new Catch("大梭鱼", 2, 8, 3),
            new Catch("神仙鱼",0,2,1), new Catch("灯笼鱼",0,3,1),
            new Catch("黑鳍礁鲨",3,14,4), new Catch("虎鲨",4,21,5),
            new Catch("大白鲨",5,30,6), new Catch("小丑鱼",0,1,1)
        };

        readonly int[] ranks = new int[Count];
        public int XP { get; private set; }
        public int Stage { get; private set; }
        public float Earned { get; private set; }
        public int Spent { get; private set; }
        public float Available => Earned - Spent;
        public int Rank(int i) => ranks[i];
        public bool MaxForm => Stage == Thresholds.Length - 1;
        public bool MaxSkills => Spent >= Cap;
        public bool CanBuy(int i) => !MaxSkills && i >= 0 && i < Count && ranks[i] < Limit && Available >= Cost;

        public void Reset()
        {
            Array.Clear(ranks, 0, Count);
            XP = Stage = Spent = 0; Earned = 0;
        }

        public bool Feed(int kind)
        {
            if (kind < 0 || kind >= Prey.Length || Stage < Prey[kind].MinStage) return false;
            XP += Prey[kind].XP;
            Earned = Math.Min(Cap, Earned + Prey[kind].SP);
            while (!MaxForm && XP >= Thresholds[Stage + 1]) Stage++;
            return true;
        }

        public bool Upgrade(int i)
        {
            if (!CanBuy(i)) return false;
            ranks[i]++;
            Spent += Cost;
            return true;
        }

        public bool Special(int i) => ranks[i] >= 5;
        public float TurnRate => Special(0) ? 1.28f : 1;
        public int ExtraCatch => Special(1) ? 1 : 0;
        public float MealBonus => Special(2) ? 1.5f : 1;
        public float CrushRate => Special(3) ? .32f : 1;
        public float DashDepth => Special(4) ? 1.6f : 1;
        public float ScanRadius => Special(5) ? 10 : 6;
        public float SwimRate => 1 + .03f * ranks[0];
        public float BiteRadius => 1 + .04f * ranks[1];
        public int Capacity => 100 + 4 * ranks[2];
        public float HungerRate => 1 - .02f * ranks[2];
        public float DamageRate => 1 - .05f * ranks[3];
        public float SprintDrain => 24 * (1 - .03f * ranks[4]);
        public float Recovery => 14 * (1 + .04f * ranks[4]);
        public int Range => 32 + 2 * ranks[5];
        public float WarningRange => 10 + .8f * ranks[5];
    }
}
