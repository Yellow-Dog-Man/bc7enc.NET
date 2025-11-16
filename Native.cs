namespace bc7enc.NET;

using System.Runtime.InteropServices;
using static bc7enc.NET.Types;

internal static partial class Native
{
	public const string LIBNAME = "bc7enc";

	[LibraryImport(LIBNAME, EntryPoint = "encode_pixels")]
	public static unsafe partial ErrorCode EncodeImage(byte* pixels, byte* output,
		uint width, uint height, EncodeFormat format, byte perceptual);
}
