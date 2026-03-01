using Unity.Netcode;

public struct Inventory : INetworkSerializeByMemcpy
{
    public ulong Slot0;
    public ulong Slot1;
    public ulong Slot2;

    public bool Occupied0;
    public bool Occupied1;
    public bool Occupied2;
}

