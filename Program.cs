using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement data)
{
    static int[] Dimensions(JsonElement value)
    {
        var result=value.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        if(result.Length!=2||result.Any(x=>x<=0))throw new ArgumentException("Expected positive dimensions");
        return result;
    }
    var sheet=Dimensions(data.GetProperty("sheet"));
    var panel=Dimensions(data.GetProperty("panel"));
    var kerf=data.GetProperty("kerf").GetInt32();
    if(kerf<0)throw new ArgumentException("Kerf cannot be negative");
    long Fit(int available,int piece)=>((long)available+kerf)/((long)piece+kerf);
    var normal=Fit(sheet[0],panel[0])*Fit(sheet[1],panel[1]);
    var flipped=Fit(sheet[0],panel[1])*Fit(sheet[1],panel[0]);
    return new {pieces=Math.Max(normal,flipped),rotated=flipped>normal,normal,flipped};
}
