using System;

namespace Urbanworks.Domain
{
    public enum LotType : uint
    {
        Unassigned, SingleFamily, Duplex, Multifamily, MixedUse, LocalRetail, GeneralRetail, LightIndustry, Civic, Park
    }

    public enum LotUse : byte
    {
        Unassigned, Residential, MixedUse, Commercial, Industrial, Civic, Green
    }

    public enum LotLifecycle : byte
    {
        Unassigned, PreConstruction, BuiltLocked
    }

    public enum LotParking : byte
    {
        None, Side, Rear, Basement, Structure
    }

    public readonly struct LotDefinition : IEquatable<LotDefinition>
    {
        public LotType Type { get; }
        public LotUse Use => UseOf(Type);
        public LotLifecycle Lifecycle { get; }
        public double MaxHeight { get; }
        public double MaxCoverage { get; }
        public LotParking Parking { get; }
        public bool IsLocked => Lifecycle==LotLifecycle.BuiltLocked;

        private LotDefinition(LotType type,LotLifecycle lifecycle,double height,double coverage,LotParking parking)
        {
            Type=type;
            Lifecycle=lifecycle;
            MaxHeight=height;
            MaxCoverage=coverage+0.0;
            Parking=parking;
        }

        public static LotUse UseOf(LotType type) => type switch
        {
            LotType.SingleFamily or LotType.Duplex or LotType.Multifamily => LotUse.Residential,
            LotType.MixedUse => LotUse.MixedUse,
            LotType.LocalRetail or LotType.GeneralRetail => LotUse.Commercial,
            LotType.LightIndustry => LotUse.Industrial,
            LotType.Civic => LotUse.Civic,
            LotType.Park => LotUse.Green,
            _ => LotUse.Unassigned
        };

        public static bool TryCreate(LotType type,LotLifecycle lifecycle,double height,double coverage,
            LotParking parking,out LotDefinition definition)
        {
            definition=default;
            if(UseOf(type)==LotUse.Unassigned ||
                (lifecycle!=LotLifecycle.PreConstruction && lifecycle!=LotLifecycle.BuiltLocked) ||
                !Point.IsFinite(height) || height<=0 || !Point.IsFinite(coverage) || coverage<0 || coverage>1 ||
                parking>LotParking.Structure)return false;
            definition=new LotDefinition(type,lifecycle,height,coverage,parking);
            return true;
        }

        public bool Equals(LotDefinition other) => Type==other.Type && Lifecycle==other.Lifecycle &&
            MaxHeight==other.MaxHeight && MaxCoverage==other.MaxCoverage && Parking==other.Parking;

        public override bool Equals(object other) => other is LotDefinition definition && Equals(definition);
        public override int GetHashCode() => HashCode.Combine(Type,Lifecycle,MaxHeight,MaxCoverage,Parking);
    }
}
