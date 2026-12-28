using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;

namespace SwiftlyS2.Core.NetMessages;

// The wrapper is its own accessor, so each message costs one object instead of two.
internal class TypedProtobuf<T> : ProtobufAccessor, INativeHandle where T : ITypedProtobuf<T>
{

    public IProtobufAccessor Accessor => this;

    public TypedProtobuf( nint handle ) : base(handle)
    {
    }
}