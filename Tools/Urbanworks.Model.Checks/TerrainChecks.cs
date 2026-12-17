using System;
using Urbanworks.Application;
using Urbanworks.Domain;

// U07.0 · ITerrain/FlatTerrain: the flat terrain at 0.0 reproduces the ground every network assumed so far.
static class TerrainChecks
{
    static void Check(bool passed,string name)
    {
        if(!passed)throw new Exception("U07.0 · "+name);
    }

    public static void Run()
    {
        var random=new Random(70);
        ITerrain zero=FlatTerrain.Zero;
        for(int i=0;i<10000;i++)
        {
            var p=new Point((random.NextDouble()-.5)*1e7,(random.NextDouble()-.5)*1e7);
            Check(BitConverter.DoubleToInt64Bits(zero.HeightAt(p))==0,"FlatTerrain.Zero returns +0.0 bit for bit");
        }
        foreach(var p in new[]{new Point(double.NaN,0),new Point(double.PositiveInfinity,double.NegativeInfinity),new Point(-0.0,-0.0)})
            Check(BitConverter.DoubleToInt64Bits(zero.HeightAt(p))==0,"FlatTerrain ignores the queried point");
        Check(new FlatTerrain(-3.25).HeightAt(new Point(10,-20))==-3.25,"FlatTerrain keeps its height");
        foreach(double bad in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})
        {
            bool refused=false;
            try{new FlatTerrain(bad);}catch(ArgumentOutOfRangeException){refused=true;}
            Check(refused,"FlatTerrain refuses a non-finite height");
        }
        var book=new Sketchbook();
        Check(ReferenceEquals(book.Terrain,FlatTerrain.Zero),"a new city starts on FlatTerrain.Zero");
        Check(ReferenceEquals(Sketchbook.Open(book.Save()).Terrain,FlatTerrain.Zero),"a reopened network stays on FlatTerrain.Zero");
        Console.WriteLine("U07.0 · ITerrain and FlatTerrain(0): height +0.0 bit for bit, non-finite height refused, new and reopened city on flat terrain");
    }
}
