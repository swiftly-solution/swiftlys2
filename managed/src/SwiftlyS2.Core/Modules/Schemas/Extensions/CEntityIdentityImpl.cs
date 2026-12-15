using System.Runtime.CompilerServices;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Core.EntitySystem;

namespace SwiftlyS2.Core.SchemaDefinitions;

internal partial class CEntityIdentityImpl
{

  public CEntityInstance EntityInstance {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get {
      var instPtr = Address.Read<nint>();
      if (instPtr == 0) return new CEntityInstanceImpl(0);

      var slot = Address.Read<uint>(0x10) & 0x7FFFu;
      var bySlot = EntityManager.GetEntityByIndex(slot);
      if (bySlot != null && bySlot.Address == instPtr)
      {
        return bySlot;
      }

      return EntityManager.GetEntityByAddress(instPtr) ?? new CEntityInstanceImpl(instPtr);
    }
  }

  public CHandle<CEntityInstance> EntityHandle => new(Address.Read<uint>(0x10));

}
