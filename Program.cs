const string oPath = "..\\..\\..\\resources\\SuperBowl.txt";
const string nPath = "..\\..\\..\\resources\\SuperBowlNew.txt";


List<Donto> dontok = [];

using StreamReader sr = new(oPath);
_ = sr.ReadLine();
while (!sr.EndOfStream) dontok.Add(new(sr.ReadLine()));

Console.WriteLine($"4f: dontok szama: {dontok.Count}");

var f5 = dontok.Average(d => d.GyoztesPont - d.VesztesPont);
Console.WriteLine($"5f: pontkulonbseg atlaga: {f5:0.0}");

var f6 = dontok.MaxBy(d => d.Nezoszam);
Console.WriteLine($"6f: legtobb nezo:\n{f6}");


Dictionary<string, int> csr = [];

using StreamWriter sw = new(nPath);
foreach (var d in dontok)
{
    csr.TryAdd(d.GyoztesCsapat, 0);
    csr.TryAdd(d.VesztesCsapat, 0);
    csr[d.GyoztesCsapat]++;
    csr[d.VesztesCsapat]++;

    sw.WriteLine(
        $"{d.Ssz.ArabSsz} ({d.Datum:yyyy.MM.dd});" +
        $"{d.GyoztesCsapat} ({csr[d.GyoztesCsapat]});" +
        $"{d.VesztesCsapat} ({csr[d.VesztesCsapat]});" +
        $"{d.GyoztesPont}-{d.VesztesPont};" +
        $"{d.Nezoszam}");
}