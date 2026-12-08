using System.Globalization;
using Microsoft.Extensions.Logging.Abstractions;
using Mocale.Cache.SQLite.Abstractions;
using Mocale.Cache.SQLite.Entities;
using Mocale.Cache.SQLite.Repositories;
using SQLite;

namespace Mocale.UnitTests.Cache;

public class TranslationsRepositoryTests : IDisposable
{
	private readonly SQLiteConnection connection = new(":memory:");
	private readonly CultureInfo culture = new("sk");

	public void Dispose()
	{
		connection.Dispose();
		GC.SuppressFinalize(this);
	}

	private TranslationsRepository CreateRepository()
	{
		var provider = new Mock<IDatabaseConnectionProvider>();
		provider.Setup(m => m.GetDatabaseConnection()).Returns(connection);

		return new TranslationsRepository(provider.Object, NullLogger<TranslationsRepository>.Instance);
	}

	private void InsertDuplicates()
	{
		connection.InsertAll(new[]
		{
			new TranslationItem
			{
				CultureName = "sk",
				Key = "Hello",
				Value = "Old",
			},
			new TranslationItem
			{
				CultureName = "sk",
				Key = "Hello",
				Value = "New",
			},
		});
	}

	[Fact]
	public void GetTranslations_WhenDuplicateKeysExist_ShouldReturnLatestValue()
	{
		var repository = CreateRepository();
		InsertDuplicates();

		var result = repository.GetTranslations(culture);

		Assert.NotNull(result);
		Assert.Single(result);
		Assert.Equal("New", result["Hello"]);
	}

	[Fact]
	public void AddTranslations_WhenDuplicateKeysExist_ShouldRemoveDuplicates()
	{
		var repository = CreateRepository();
		InsertDuplicates();

		var saved = repository.AddTranslations(culture, new Dictionary<string, string>
		{
			["Hello"] = "Latest",
		});

		Assert.True(saved);
		var rows = connection.Table<TranslationItem>().ToList();
		var row = Assert.Single(rows);
		Assert.Equal("Latest", row.Value);
	}
}
