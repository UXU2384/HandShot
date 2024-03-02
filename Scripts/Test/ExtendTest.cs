using Godot;
using System;

public partial class ExtendTest : Node
{
    public override void _Ready()
    {
        PClass pClass = new();
        CClass cClass = new();

        pClass.setij(1,1);
        cClass.setij(2,2);
        cClass.getij();
    }
}
class PClass
{
    protected int i = 0;
    protected int j { get; private set; }
    public virtual void setij(int iValue, int jValue)
    {
        i = iValue;
        j = jValue;
    }
}
class CClass : PClass
{/*
    public override void setij(int iValue, int jValue)
    {
        i = iValue;
        // j = jValue; error:cs0272
    }*/
    public void getij()
    {
        GD.Print($"{i} {j}");
    }
}