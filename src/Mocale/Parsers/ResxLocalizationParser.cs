using System.Xml.Linq;
using Ardalis.GuardClauses;

namespace Mocale.Parsers;

internal partial class ResxLocalizationParser(ILogger<ResxLocalizationParser> logger) : ILocalizationParser
{
	private readonly ILogger<ResxLocalizationParser> logger = Guard.Against.Null(logger);

	public Dictionary<string, string>? ParseLocalizationStream(Stream resourceStream)
	{
		try
		{
			var document = XDocument.Load(resourceStream);

			if (document.Root?.Name.LocalName != "root")
			{
				return null;
			}
			var localizations = new Dictionary<string, string>();

			foreach (var data in document.Root?.Elements("data") ?? [])
			{
				var key = data.Attribute("name")?.Value;

				if (key is null)
				{
					continue;
				}

				// Only string resources are supported, typed resources (files, images etc) have a type or mimetype
				var isString = data.Attribute("type") is null && data.Attribute("mimetype") is null;
				var value = isString ? data.Element("value")?.Value ?? string.Empty : string.Empty;

				localizations.Add(key, value);
			}

			return localizations;
		}
		catch (Exception ex)
		{
			LogAnExceptionOccurredParsingLocalizationStream(ex);
			return null;
		}
	}

	#region Logging

	[LoggerMessage(LogLevel.Error, "An exception occurred parsing localization stream")]
	partial void LogAnExceptionOccurredParsingLocalizationStream(Exception exception);

	#endregion Logging
}
