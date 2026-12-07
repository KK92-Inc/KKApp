// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

using KKApp.Backend.API.Filters;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class CoreExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddCoreServices()
        {
            builder.Services.AddOptions();
            builder.Services.AddProblemDetails();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddResponseCompression();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddControllers(o =>
            {
                // o.AddProtectedResources();
                o.Filters.Add<ServiceExceptionFilter>();
                // Agent DTOs carry raw JSON (tool arguments), there is nothing to validate inside it.
                o.ModelMetadataDetailsProviders.Add(new SuppressChildValidationMetadataProvider(typeof(JsonElement)));
            }).AddJsonOptions(o =>
            {
                ConfigureJson(o.JsonSerializerOptions);

                // Only here, never in ConfigureJson: this is what (de)serializes the controllers, but
                // Microsoft.AspNetCore.OpenApi builds its schemas from the *HTTP* options below. A custom
                // converter makes System.Text.Json describe the type as "anything", so with it in there every
                // date-time loses its `type: string` (and its nullability) and the TS types become `unknown`.
                o.JsonSerializerOptions.Converters.Add(new UtcDateTimeOffsetConverter());
            });

            // The line above only covers MVC. Microsoft.AspNetCore.OpenApi builds its schemas from the
            // *HTTP* JsonOptions instead, whose Web defaults accept numbers written as strings, which
            // the document then spells as `"type": ["integer", "string"]` with a regex pattern.
            builder.Services.ConfigureHttpJsonOptions(o => ConfigureJson(o.SerializerOptions));
            return builder;
        }
    }

    private static void ConfigureJson(JsonSerializerOptions options)
    {
        options.NumberHandling = JsonNumberHandling.Strict;
        options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    }
}

/// <summary>
/// Convert all incoming and outgoing date times always to and from UTC.
/// </summary>
internal class UtcDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.GetDateTimeOffset().ToUniversalTime();
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToUniversalTime());
    }
}