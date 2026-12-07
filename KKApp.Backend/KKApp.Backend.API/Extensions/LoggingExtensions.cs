// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Serilog;
using Serilog.Templates;
using Serilog.Templates.Themes;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class LoggingExtensions
{
    private static readonly ExpressionTemplate Template = new(
        "[{@t:HH:mm:ss} {@l:u3}{#if @tr is not null} ({substring(@tr,0,4)}:{substring(@sp,0,4)}){#end}] {@m}\n{@x}",
        theme: TemplateTheme.Code
    );

    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddLogging()
        {
            Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

            builder.Services.AddSerilog((services, lc) => lc
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .WriteTo.Console(Template),
            true);

            Log.Information("Starting up...");
            return builder;
        }
    }
}