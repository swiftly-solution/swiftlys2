using System.Collections;
using SwiftlyS2.Shared.NetMessages;

namespace SwiftlyS2.Core.NetMessages;

internal class ProtobufRepeatedFieldValueType<T>( IProtobufAccessor protobuf, int fieldNumber ) : IProtobufRepeatedFieldValueType<T>
{
    public int Count => protobuf.GetRepeatedFieldSize(fieldNumber);

    public bool IsReadOnly => false;

    public T this[int index] {
        get => protobuf.GetRepeated<T>(fieldNumber, index);
        set => protobuf.SetRepeated(fieldNumber, index, value);
    }

    public void Add( T item )
    {
        protobuf.Add(fieldNumber, item);
    }

    public void Clear()
    {
        protobuf.ClearRepeatedField(fieldNumber);
    }

    public bool Contains( T item )
    {
        for (var i = 0; i < Count; i++)
        {
            if (this[i]?.Equals(item) ?? false)
            {
                return true;
            }
        }
        return false;
    }

    public void CopyTo( T[] array, int arrayIndex )
    {
        for (var i = 0; i < Count; i++)
        {
            array[arrayIndex + i] = this[i];
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
        {
            yield return this[i];
        }
    }

    public int IndexOf( T item )
    {
        for (var i = 0; i < Count; i++)
        {
            if (this[i]?.Equals(item) ?? false)
            {
                return i;
            }
        }
        return -1;
    }

    public void Insert( int index, T item )
    {
        protobuf.Add(fieldNumber, item);
    }

    public bool Remove( T item )
    {
        throw new NotSupportedException("Removing element from a protobuf repeated field is not supported.");
    }

    public void RemoveAt( int index )
    {
        throw new NotSupportedException("Removing element from a protobuf repeated field is not supported.");
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}


internal class ProtobufRepeatedFieldSubMessageType<T>( IProtobufAccessor protobuf, int fieldNumber ) : IProtobufRepeatedFieldSubMessageType<T> where T : ITypedProtobuf<T>
{
    public int Count => protobuf.GetRepeatedFieldSize(fieldNumber);

    public T Get( int index )
    {
        return T.Wrap(protobuf.GetRepeatedNestedMessage(fieldNumber, index), false);
    }

    public T Add()
    {
        return T.Wrap(protobuf.AddNestedMessage(fieldNumber), false);
    }

    public void Clear()
    {
        protobuf.ClearRepeatedField(fieldNumber);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
        {
            yield return Get(i);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}