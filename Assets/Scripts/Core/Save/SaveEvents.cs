namespace Game.Core.Save
{
    public readonly struct SaveRequestedEvent { public readonly string Slot; public SaveRequestedEvent(string s)=>Slot=s; }
    public readonly struct LoadRequestedEvent { public readonly string Slot; public LoadRequestedEvent(string s)=>Slot=s; }
    public readonly struct SaveCompletedEvent { public readonly string Slot; public SaveCompletedEvent(string s)=>Slot=s; }
    public readonly struct LoadCompletedEvent { public readonly string Slot; public readonly bool Ok; public LoadCompletedEvent(string s,bool ok){Slot=s;Ok=ok;} }
}
