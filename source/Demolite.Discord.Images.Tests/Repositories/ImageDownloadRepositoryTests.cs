using System.Net;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Repositories;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Repositories;

[TestClass]
public class ImageDownloadRepositoryTests
{
	private const string Url = "https://cdn/image.png";

	[TestMethod]
	public async Task DownloadAsync_WithinLimit_ReturnsData()
	{
		var repository = RepositoryServing(new byte[100], reportLength: true);

		var result = await repository.DownloadAsync(Url, 100);

		Assert.AreEqual(100, result.Value!.Length);
	}

	[TestMethod]
	public async Task DownloadAsync_ReportedSizeAboveLimit_ReturnsTooLarge()
	{
		var repository = RepositoryServing(new byte[101], reportLength: true);

		var result = await repository.DownloadAsync(Url, 100);

		Assert.AreEqual(ImageErrors.TooLarge, result.Error!.Code);
	}

	[TestMethod]
	public async Task DownloadAsync_UnreportedSizeAboveLimit_ReturnsTooLarge()
	{
		var repository = RepositoryServing(new byte[101], reportLength: false);

		var result = await repository.DownloadAsync(Url, 100);

		Assert.AreEqual(ImageErrors.TooLarge, result.Error!.Code);
	}

	[TestMethod]
	public async Task DownloadAsync_ServerError_ReturnsDownloadFailed()
	{
		var repository = new ImageDownloadRepository(FactoryFor(new StubHandler(HttpStatusCode.NotFound, [], true)));

		var result = await repository.DownloadAsync(Url, 100);

		Assert.AreEqual(ImageErrors.DownloadFailed, result.Error!.Code);
	}

	private static ImageDownloadRepository RepositoryServing(byte[] data, bool reportLength)
		=> new(FactoryFor(new StubHandler(HttpStatusCode.OK, data, reportLength)));

	private static IHttpClientFactory FactoryFor(HttpMessageHandler handler)
	{
		var factory = Substitute.For<IHttpClientFactory>();
		factory.CreateClient(Arg.Any<string>()).Returns(_ => new HttpClient(handler, disposeHandler: false));
		return factory;
	}

	/// <summary>
	/// Answers every request with the status and data, with or without a reported content length.
	/// </summary>
	private sealed class StubHandler(HttpStatusCode status, byte[] data, bool reportLength) : HttpMessageHandler
	{
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			HttpContent content = reportLength
				? new ByteArrayContent(data)
				: new StreamContent(new UnknownLengthStream(data));

			return Task.FromResult(new HttpResponseMessage(status) { Content = content });
		}
	}

	/// <summary>
	/// A readable stream that does not report its length.
	/// </summary>
	private sealed class UnknownLengthStream(byte[] data) : MemoryStream(data)
	{
		public override bool CanSeek => false;
	}
}
