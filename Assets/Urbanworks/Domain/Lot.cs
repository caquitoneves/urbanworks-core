using System;

namespace Urbanworks.Domain
{
    // Territorial unit of the city (ADR 0010 §1): a stable identity and a validated boundary.
    // LotId is monotonic and never reused; splitting or merging ends identities and creates new ones.
    // Frontages arrive with the road-to-lot contract (U08.4/U08.5); no other field is reserved.
    public sealed class Lot
    {
        public Lot(long id,LotPolygon boundary,LotDefinition definition=default)
        {
            if(id<1)throw new ArgumentOutOfRangeException(nameof(id));
            Id=id;
            Boundary=boundary??throw new ArgumentNullException(nameof(boundary));
            Definition=definition;
        }

        public long Id {get;}
        public LotPolygon Boundary {get;}
        public LotDefinition Definition {get;}
    }
}
