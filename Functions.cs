namespace bc7enc.NET;

using static bc7enc.NET.Types;

public static class Functions
{
	public static string ErrorCodeString(ErrorCode ec)
	{
		return ec switch {
			ErrorCode.Ok => "Ok",
			ErrorCode.ImgTooBig => "Image exceeds size limit",
			ErrorCode.FormatInvalid => "Invalid format",
			ErrorCode.EncoderInitFailed => "Encoder initialization failed",
			ErrorCode.EncoderEncodeFailed => "Encoder encoding failed",
			_ => ":3"
		};
	}

	// same thing that's used in the native library, copied so it can be managed here
	// without making a "stateful" nint/class abstraction because I'm lazy.
	public static uint CompressedByteSize(uint width, uint height, EncodeFormat format)
	{
		uint width2 = (width + 3) >> 2;
		uint height2 = (height + 3) >> 2;
		uint blocks = width2 * height2;

		return format switch {
			EncodeFormat.BC1 or EncodeFormat.BC4 => blocks * 8,
			_ => blocks * 16
		};
	}

	// assumes:
	// - pixels = width * height * 4, is RGBA
	// - dest can hold the compressed size (see CompressedByteSize())
	private static unsafe void EncodePixels(byte* pixels, byte* dest, uint width, uint height, BC7EncParams encParams)
	{
		if (width > 16384 || height > 16384) {
			throw new Exception($"Image size {width}x{height} exceeds maximum side length of 16384.");
		}

		ErrorCode ec;
		ec = Native.EncodeImage(pixels, dest, width, height, encParams);
		if (ec != ErrorCode.Ok) {
			throw new Exception($"Exception when compressing image: {ErrorCodeString(ec)}");
		}
	}

	private static void ValidateBuffers(int pixelsLength, int destLength, uint width, uint height, EncodeFormat format)
	{
		if (width == 0 || height == 0) {
			throw new Exception($"Image size {width}x{height} must not be zero.");
		}

		var sourcesize = (ulong)width * height * 4;
		if ((ulong)pixelsLength < sourcesize) {
			throw new Exception($"Byte length of source span ({pixelsLength}) is smaller than the RGBA image size ({sourcesize})!");
		}

		var bytesize = CompressedByteSize(width, height, format);
		if (destLength < bytesize) {
			throw new Exception($"Byte length of destination span ({destLength}) is not enough to hold decoded information size ({bytesize})!");
		}
	}

	public static unsafe void EncodePixels(Span<byte> pixels, Span<byte> dest, uint width, uint height, BC7EncParams encParams)
	{
		ValidateBuffers(pixels.Length, dest.Length, width, height, encParams.TargetFormat);

		fixed (byte* ppixels = pixels) {
			fixed (byte* pdest = dest) {
				EncodePixels(ppixels, pdest, width, height, encParams);
			}
		}
	}

	public static unsafe void EncodePixels(Memory<byte> pixels, Memory<byte> dest, uint width, uint height, BC7EncParams encParams)
	{
		ValidateBuffers(pixels.Length, dest.Length, width, height, encParams.TargetFormat);

		using var p1 = pixels.Pin();
		using var p2 = dest.Pin();

		EncodePixels((byte*)p1.Pointer, (byte*)p2.Pointer, width, height, encParams);
	}

	public static byte[] EncodePixels(byte[] pixels, uint width, uint height, BC7EncParams encParams)
	{
		uint size = CompressedByteSize(width, height, encParams.TargetFormat);
		byte[] output = new byte[size];
		var s1 = new Span<byte>(pixels);
		var s2 = new Span<byte>(output);

		EncodePixels(s1, s2, width, height, encParams);

		return output;
	}
}
