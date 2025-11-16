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

	public enum EncodeFormat : uint {
		Unknown, BC1, BC3 = 3, BC4, BC5, BC7 = 7
	}
}
