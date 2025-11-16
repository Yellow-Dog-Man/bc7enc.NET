#if DEBUG

namespace bc7enc.NET;

public static class Program
{
	public static void Main(string[] args)
	{
		if (args.Length != 2) {
			Console.WriteLine("Provide an input and output.");
			Environment.Exit(1);
		}

		Console.WriteLine("Assuming input is RGBA32.");
		using var vimg = NetVips.Image.NewFromFile(args[0]);
		byte[] b;
		if (vimg.HasAlpha()) {
			b = vimg.WriteToMemory();
		} else {
			using var vimga = vimg.AddAlpha();
			b = vimga.WriteToMemory();
		}

		Console.WriteLine($"sanity check: {b[0]} {b[1]} {b[2]} {b[3]}");

		var span = new Span<byte>(b);
		byte[] pxs = Functions.EncodePixels(b, (uint)vimg.Width, (uint)vimg.Height, Types.EncodeFormat.BC3, false);

		File.WriteAllBytes(args[1], pxs);
		Console.WriteLine($"Wrote encoded texture to {args[1]}");
	}
}

#endif
