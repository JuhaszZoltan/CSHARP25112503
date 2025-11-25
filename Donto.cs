class Donto
{
    public RomaiSorszam Ssz { get; set; }
    public DateTime Datum { get; set; }
    public string GyoztesCsapat { get; set; }
    public int GyoztesPont { get; set; }
    public int VesztesPont { get; set; }
    public string VesztesCsapat { get; set; }
    public string Helyszin { get; set; }
    public string VarosAllam { get; set; }
    public int Nezoszam { get; set; }

    public override string ToString() =>
        $"\tSorszám (dátum): {Ssz.ArabSsz} ({Datum:yyyy.MM.dd.})\n" +
        $"\tGyőztes csapat: {GyoztesCsapat}, szerzett pontok: {GyoztesPont}\n" +
        $"\tVesztes csapat: {VesztesCsapat}, szerzett pontok: {VesztesPont}\n" +
        $"\tHelyszín: {Helyszin}\n" +
        $"\tVáros, állam: {VarosAllam}\n" +
        $"\tNézőszám: {Nezoszam}";

    public Donto(string s)
    {
        var v = s.Split(';');
        Ssz = new RomaiSorszam(v[0]);
        Datum = DateTime.Parse(v[1]);
        GyoztesCsapat = v[2];
        var ed = v[3].Split('-');
        GyoztesPont = int.Parse(ed[0]);
        VesztesPont = int.Parse(ed[1]);
        VesztesCsapat = v[4];
        Helyszin = v[5];
        VarosAllam = v[6];
        Nezoszam = int.Parse(v[7]);
    }

}
