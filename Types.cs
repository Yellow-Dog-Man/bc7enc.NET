using System.Runtime.InteropServices;

namespace bc7enc.NET;

// match ffi.cpp
public static class Types
{
	public enum ErrorCode : uint {
		Ok = 0,
		ImgTooBig = 1,
		FormatInvalid = 2,
		EncoderInitFailed = 3,
		EncoderEncodeFailed = 4,
	}

	public enum EncodeFormat : byte {
		Unknown, BC1, BC3 = 3, BC4, BC5, BC7 = 7
	}

	// same defaults as bc7enc itself
	[StructLayout(LayoutKind.Sequential)]
	public struct BC7EncParams
	{
		public EncodeFormat TargetFormat = EncodeFormat.BC7;
		// 0-18, 18 is highest quality
		public byte BC13_Quality = 18;
		[MarshalAs(UnmanagedType.U8)]
		public bool BC7_Perceptual = false;
		// 0-6, 6 is highest quality
		public byte BC7_Quality_Base = 6;

		public BC7EncParams() {}
	}
}
