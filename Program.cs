using Elchwinkel.Spc;

string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\"));
string filePath = $"{projectDirectory}SERS4_RamanShift_3.spc";

//Loading spc file into memory
var spc = SpcReader.Read(filePath);

/*
foreach (var kv in spc.MetaData)
{
    Console.WriteLine($"    {kv.Key} = {kv.Value}");
}
//Accessing the y-values of first spectrum
double[] yValues = spc.Spectra[0].Y;
Console.WriteLine("yValues.Length --- " + yValues.Length);
*/

Console.WriteLine($"spc.Date --- {spc.Date}");
Console.WriteLine($"spc.Memo --- {spc.Memo}");
Console.WriteLine($"spc.MetaData --- {spc.MetaData}");
Console.WriteLine($"spc.MetaData.Count --- {spc.MetaData.Count}");
Console.WriteLine($"spc.BinaryData --- {spc.BinaryData}");
Console.WriteLine($"spc.ResolutionDescription --- {spc.ResolutionDescription}");
Console.WriteLine($"spc.SourceInstrument --- {spc.SourceInstrument}");
Console.WriteLine();
Console.WriteLine($"spc.Spectra --- {spc.Spectra}");
Console.WriteLine($"spc.Spectra.Length --- {spc.Spectra.Length}");
Console.WriteLine($"spc.Spectra[0].X --- {spc.Spectra[0].X}");
Console.WriteLine($"spc.Spectra[0].X.Length --- {spc.Spectra[0].X.Length}");
Console.WriteLine($"spc.Spectra[0].Y --- {spc.Spectra[0].Y}");
Console.WriteLine($"spc.Spectra[0].Y.Length --- {spc.Spectra[0].Y.Length}");
Console.WriteLine();
Console.WriteLine($"spc.XUnit --- {spc.XUnit}");
Console.WriteLine($"spc.XUnit.Name --- {spc.XUnit.Name}");
Console.WriteLine($"spc.XUnit.Code --- {spc.XUnit.Code}");
Console.WriteLine();
Console.WriteLine($"spc.YUnit --- {spc.YUnit}");
Console.WriteLine($"spc.YUnit.Name --- {spc.YUnit.Name}");
Console.WriteLine($"spc.YUnit.Code --- {spc.YUnit.Code}");