using System.Runtime.CompilerServices;
using static bc7enc.NET.Types;

namespace bc7enc.NET.Tests;

[TestClass]
public class EncodeTests
{
	[TestMethod]
	[DataRow(1u, 1u, 16)]
	[DataRow(2u, 2u, 16)]
	[DataRow(3u, 5u, 32)]
	[DataRow(4u, 4u, 16)]
	[DataRow(5u, 7u, 64)]
	[DataRow(13u, 1u, 64)]
	public void Bc7OutputSize(uint width, uint height, int expected)
	{
		var source = new byte[width * height * 4];
		Array.Fill(source, (byte)128);

		// guard bytes catch the native side writing past the reported size
		var target = new byte[expected + 16];
		Array.Fill(target, (byte)0xAB);

		Functions.EncodePixels(source.AsSpan(), target.AsSpan(), width, height, new BC7EncParams());

		Assert.AreEqual(expected, Functions.EncodePixels(source, width, height, new BC7EncParams()).Length);
		Assert.IsTrue(target.Take(expected).Any(b => b != 0xAB));
		Assert.IsTrue(target.Skip(expected).All(b => b == 0xAB));
	}

	[TestMethod]
	[DataRow(0u, 4u, 64, 16, "must not be zero")]
	[DataRow(4u, 0u, 64, 16, "must not be zero")]
	[DataRow(4u, 4u, 63, 16, "source span")]
	[DataRow(4u, 4u, 64, 15, "destination span")]
	[DataRow(16385u, 1u, 65540, 65552, "maximum side length")]
	public void InvalidBuffersThrow(uint width, uint height, int sourceLength, int targetLength, string message)
	{
		var source = new byte[sourceLength];
		var target = new byte[targetLength];

		var span = Assert.ThrowsException<Exception>(() =>
			Functions.EncodePixels(source.AsSpan(), target.AsSpan(), width, height, new BC7EncParams()));
		var memory = Assert.ThrowsException<Exception>(() =>
			Functions.EncodePixels(source.AsMemory(), target.AsMemory(), width, height, new BC7EncParams()));

		StringAssert.Contains(span.Message, message);
		StringAssert.Contains(memory.Message, message);
	}

	[TestMethod]
	public void NativeErrorIsNamed()
	{
		var encParams = new BC7EncParams { TargetFormat = EncodeFormat.Unknown };

		var error = Assert.ThrowsException<Exception>(() => Functions.EncodePixels(new byte[64], 4, 4, encParams));

		StringAssert.Contains(error.Message, "Invalid format");
	}

	[TestMethod]
	public void ParamsMatchNativeSize() => Assert.AreEqual(4, Unsafe.SizeOf<BC7EncParams>());
}
