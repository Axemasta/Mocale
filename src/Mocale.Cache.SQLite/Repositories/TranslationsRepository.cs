using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Mocale.Cache.SQLite.Repositories;

[UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "sqlite-net only reflects over TranslationItem, which is preserved by the DynamicDependency on the constructor.")]
internal partial class TranslationsRepository : RepositoryBase, ITranslationsRepository
{
	private readonly Lock writeLock = new();

	#region Constructors

	[DynamicDependency(DynamicallyAccessedMemberTypes.All, typeof(TranslationItem))]
	public TranslationsRepository(
		IDatabaseConnectionProvider databaseConnectionProvider,
		ILogger<TranslationsRepository> logger)
		: base(
			databaseConnectionProvider,
			logger)
	{
		Connection.CreateTable<TranslationItem>();
	}

	#endregion Constructors

	#region Methods

	private static List<TranslationItem> CreateEntities(CultureInfo cultureInfo, Dictionary<string, string> translations)
	{
		var entities = new List<TranslationItem>();

		foreach (var translation in translations)
		{
			entities.Add(new TranslationItem
			{
				CultureName = cultureInfo.Name,
				Key = translation.Key,
				Value = translation.Value,
			});
		}

		return entities;
	}

	#endregion Methods

	#region Interface Implementations

	/// <inheritdoc />
	public Dictionary<string, string>? GetTranslations(CultureInfo cultureInfo)
	{
		try
		{
			var entities = Connection.Table<TranslationItem>()
				.Where(t => t.CultureName == cultureInfo.Name)
				.ToList();

			if (entities is null || entities.Count < 1)
			{
				LogNoCachedTranslationsFoundForCultureCultureName(logger, cultureInfo.Name);
				return null;
			}

			// Duplicate rows may exist in older caches, the most recent row wins
			return entities
				.GroupBy(t => t.Key)
				.ToDictionary(g => g.Key, g => g.OrderByDescending(t => t.Id).First().Value);
		}
		catch (Exception ex)
		{
			LogAnExceptionOccurredRetrievingTranslationsForCultureCultureName(logger, ex, cultureInfo);
			return null;
		}
	}

	/// <inheritdoc />
	public bool AddTranslations(CultureInfo cultureInfo, Dictionary<string, string> translations)
	{
		try
		{
			lock (writeLock)
			{
				return AddTranslationsInternal(cultureInfo, translations);
			}
		}
		catch (Exception ex)
		{
			LogAnExceptionOccurredAddingTranslationsToTheDatabaseForCultureCultureName(logger, ex, cultureInfo.Name);
			return false;
		}
	}

	private bool AddTranslationsInternal(CultureInfo cultureInfo, Dictionary<string, string> translations)
	{
		{
			// Check existing
			var allEntities = Connection.Table<TranslationItem>()
				.Where(t => t.CultureName == cultureInfo.Name)
				.ToList();

			// Remove duplicate rows left behind by earlier races, keeping the most recent
			var currentEntities = new List<TranslationItem>();

			foreach (var group in allEntities.GroupBy(t => t.Key))
			{
				var ordered = group.OrderByDescending(t => t.Id).ToList();
				currentEntities.Add(ordered[0]);

				foreach (var duplicate in ordered.Skip(1))
				{
					Connection.Delete(duplicate);
				}
			}

			var existingKeys = currentEntities.ToDictionary(c => c.Key, c => c);

			var transactionHistory = new List<bool>();

			var newTranslations = translations.Where(t => !existingKeys.ContainsKey(t.Key))
				.ToDictionary(d => d.Key, d => d.Value);

			if (newTranslations.Count > 0)
			{
				var entities = CreateEntities(cultureInfo, newTranslations);

				var rows = Connection.InsertAll(entities);

				transactionHistory.Add(rows == entities.Count);
			}

			var deletedValues = currentEntities.Where(t => translations.All(c => c.Key != t.Key))
				.ToList();

			if (deletedValues.Count > 0)
			{
				var rows = 0;

				foreach (var valueToDelete in deletedValues)
				{
					rows += Connection.Delete(valueToDelete);
				}

				transactionHistory.Add(rows == deletedValues.Count);
			}

			var updatedValues = currentEntities.Where(t => translations.Any(c => c.Key == t.Key && c.Value != t.Value))
				.ToList();

			if (updatedValues.Count > 0)
			{
				foreach (var translation in updatedValues)
				{
					var newValue = translations.FirstOrDefault(t => t.Key == translation.Key);

					translation.Value = newValue.Value;
				}

				var rows = Connection.UpdateAll(updatedValues);

				transactionHistory.Add(rows == updatedValues.Count);
			}

			return transactionHistory.All(t => t);
		}
	}


	/// <inheritdoc />
	public bool DeleteTranslations(CultureInfo cultureInfo)
	{
		try
		{
			var entities = Connection.Table<TranslationItem>()
				.Where(t => t.CultureName == cultureInfo.Name)
				.ToList();

			if (entities is null || entities.Count < 1)
			{
				LogNoTranslationsToDeleteForCultureCultureName(logger, cultureInfo.Name);
				return false;
			}

			var expectedCount = entities.Count;

			var rows = Connection.Delete(entities);

			return expectedCount == rows;
		}
		catch (Exception ex)
		{
			LogAnExceptionOccurredDeletingTranslationsForCultureCultureName(logger, ex, cultureInfo);
			return false;
		}
	}

	#endregion Interface Implementations

	#region Logging

	[LoggerMessage(LogLevel.Trace, "No cached translations found for culture: {CultureName}")]
	static partial void LogNoCachedTranslationsFoundForCultureCultureName(ILogger logger, string cultureName);

	[LoggerMessage(LogLevel.Warning, "No translations to delete for culture: {CultureName}")]
	static partial void LogNoTranslationsToDeleteForCultureCultureName(ILogger logger, string cultureName);

	[LoggerMessage(LogLevel.Error, "An exception occurred retrieving translations for culture: {CultureName}")]
	static partial void LogAnExceptionOccurredRetrievingTranslationsForCultureCultureName(ILogger logger, Exception exception, CultureInfo cultureName);

	[LoggerMessage(LogLevel.Error, "An exception occurred adding translations to the database for culture: {CultureName}")]
	static partial void LogAnExceptionOccurredAddingTranslationsToTheDatabaseForCultureCultureName(ILogger logger, Exception exception, string cultureName);

	[LoggerMessage(LogLevel.Error, "An exception occurred deleting translations for culture: {CultureName}")]
	static partial void LogAnExceptionOccurredDeletingTranslationsForCultureCultureName(ILogger logger, Exception exception, CultureInfo cultureName);

	#endregion Logging
}
