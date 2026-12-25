using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WebTemplate;

public static partial class HttpFileGeneratorExtensions
{
    private static readonly string[] Methods = ["get", "post", "put", "delete"];

    [GeneratedRegex(@"[^A-Za-z0-9_]")]
    private static partial Regex NameRegex();

    [GeneratedRegex(@"\{([^{}]+)\}")]
    private static partial Regex PathRegex();

    public static async Task<string> GenerateRequestsHttpFileAsync(this WebApplication app, string outputFile = "Requests.http", string documentName = "v1", CancellationToken cancellationToken = default)
    {
        var provider = app.Services.GetRequiredKeyedService<IOpenApiDocumentProvider>(documentName);
        var document = await provider.GetOpenApiDocumentAsync(cancellationToken);
        var json = await document.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1, cancellationToken);
        var spec = JsonNode.Parse(json)?.AsObject() ?? [];

        var url = GetBaseUrl(app);
        var content = Generate(spec, url, app);

        var file = Path.GetFullPath(outputFile, app.Environment.ContentRootPath);

        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllTextAsync(file, content, cancellationToken);
        return outputFile;
    }

    private static string GetBaseUrl(WebApplication app)
    {
        return app.Configuration["urls"]?
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .FirstOrDefault() ?? "https://localhost:7000";
    }

    private static string Generate(JsonObject document, string baseUrl, WebApplication app)
    {
        var sb = new StringBuilder();
        var used = new HashSet<string>(["BaseUrl"], StringComparer.OrdinalIgnoreCase);
        sb.AppendLine($"@BaseUrl = {baseUrl}\n");

        if (document["paths"] is not JsonObject paths)
        {
            return sb.ToString();
        }

        foreach (var (path, value) in paths)
        {
            if (value is not JsonObject pathItem)
            {
                continue;
            }

            pathItem = Resolve(pathItem, document);

            foreach (var (method, operationNode) in pathItem)
            {
                if (!Methods.Contains(method, StringComparer.OrdinalIgnoreCase) || operationNode is not JsonObject operation)
                {
                    continue;
                }

                var variables = new Dictionary<string, string>();
                var definitions = new List<string>();
                var query = new List<string>();
                var headers = new List<string>();

                foreach (var parameter in GetParameters(pathItem, operation, document))
                {
                    var name = Text(parameter["name"]);
                    var location = Text(parameter["in"]);

                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }

                    var schema = parameter["schema"] as JsonObject;
                    var sample = Sample(schema, document);

                    if (Example(parameter) is { } example)
                    {
                        sample = example;
                    }

                    if (location == "query" && schema != null && SchemaType(Resolve(schema, document)) == "array")
                    {
                        var items = sample is JsonArray array ? array : new JsonArray(sample?.DeepClone());
                        int count = Random.Shared.Next(2, 6);

                        for (var i = 0; i < items.Count; i++)
                        {
                            for (int j = 0; j < count; j++)
                            {
                                var variable = UniqueName($"{name}{j + 1}", used);
                                definitions.Add($"@{variable} = {VariableValue(items[i])}");
                                query.Add($"{Uri.EscapeDataString(name)}={{{{{variable}}}}}");
                            }
                        }

                        continue;
                    }

                    var variableName = UniqueName(name, used);

                    definitions.Add($"@{variableName} = {VariableValue(sample)}");

                    switch (location)
                    {
                        case "path":
                            variables[name] = variableName;
                            break;

                        case "query":
                            query.Add($"{Uri.EscapeDataString(name)}={{{{{variableName}}}}}");
                            break;

                        case "header":
                            headers.Add($"{name}: {{{{{variableName}}}}}");
                            break;
                    }
                }

                var requestPath = PathRegex().Replace(path, match =>
                {
                    var name = match.Groups[1].Value;

                    if (!variables.TryGetValue(name, out var variable))
                    {
                        variable = UniqueName(name, used);
                        definitions.Add($"@{variable} = Sample");
                    }

                    return "{{" + variable + "}}";
                });

                if (query.Count > 0)
                {
                    requestPath += "?" + string.Join("&", query);
                }

                var (body, contentType) = GetBody(operation, document, app);

                var controller = (operation["tags"] as JsonArray)?
                    .Select(Text)
                    .FirstOrDefault() ?? "Unknown";

                var action = Text(operation["operationId"]) ??
                    path.Trim('/').Split('/').LastOrDefault(x => !x.StartsWith('{')) ??
                    "Unknown";

                var parameters = GetParameters(pathItem, operation, document)
                    .Select(p => Text(p["name"]))
                    .Where(x => !string.IsNullOrWhiteSpace(x));

                sb.Append($"### HTTP Metoda: {method.ToUpperInvariant()}, ");
                sb.Append($"Kontroler: {controller}, ");
                sb.Append($"Metoda: {action}, ");
                sb.AppendLine($"Parametri: {string.Join(", ", parameters)}");

                foreach (var definition in definitions)
                {
                    sb.AppendLine(definition);
                }

                if (definitions.Count > 0)
                {
                    sb.AppendLine();
                }

                sb.AppendLine($"{method.ToUpperInvariant()} {{{{BaseUrl}}}}{requestPath}");

                foreach (var header in headers)
                {
                    sb.AppendLine(header);
                }

                if (body != null)
                {
                    sb.AppendLine($"Content-Type: {contentType}");
                }

                sb.AppendLine();

                if (body != null)
                {
                    sb.AppendLine(body.ToJsonString(new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }));
                }

                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private static List<JsonObject> GetParameters(JsonObject path, JsonObject operation, JsonObject document)
    {
        var result = new Dictionary<string, JsonObject>(StringComparer.OrdinalIgnoreCase);

        void Add(JsonNode? node)
        {
            if (node is not JsonObject source)
            {
                return;
            }

            var parameter = Resolve(source, document);
            var name = Text(parameter["name"]);
            var location = Text(parameter["in"]);

            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(location))
            {
                result[$"{location}:{name}"] = parameter;
            }
        }

        if (path["parameters"] is JsonArray pathParameters)
        {
            foreach (var p in pathParameters)
            {
                Add(p);
            }
        }

        if (operation["parameters"] is JsonArray operationParameters)
        {
            foreach (var p in operationParameters)
            {
                Add(p);
            }
        }

        return [.. result.Values];
    }

    private static HashSet<string> GetNotMappedProperties(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IspitContext>();

        return dbContext.Model.GetEntityTypes()
            .SelectMany(entity => entity.ClrType.GetProperties())
            .Where(property => property.IsDefined(typeof(NotMappedAttribute), true))
            .Select(property => property.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static (JsonNode? Body, string? ContentType) GetBody(JsonObject operation, JsonObject document, WebApplication app)
    {
        if (operation["requestBody"] is not JsonObject requestBody)
        {
            return (null, null);
        }

        requestBody = Resolve(requestBody, document);

        if (requestBody["content"] is not JsonObject content)
        {
            return (null, null);
        }

        var media = content.FirstOrDefault(x =>
            x.Key.Equals("application/json", StringComparison.OrdinalIgnoreCase) ||
            x.Key.EndsWith("+json", StringComparison.OrdinalIgnoreCase));

        if (media.Value is not JsonObject definition || definition["schema"] is not JsonObject rawSchema)
        {
            return (null, null);
        }

        var schema = Resolve(rawSchema, document);

        if (schema["properties"] is not JsonObject properties)
        {
            return (Sample(schema, document), media.Key);
        }

        var body = new JsonObject();
        var notMapped = GetNotMappedProperties(app);

        var candidates = new List<(string Name, JsonObject Property)>();

        foreach (var (name, rawProperty) in properties)
        {
            if (name.Equals("id", StringComparison.OrdinalIgnoreCase) || notMapped.Contains(name) || rawProperty is not JsonObject property)
            {
                continue;
            }

            property = Resolve(property, document);

            if (!IsTrue(property["readOnly"]))
            {
                candidates.Add((name, property));
            }
        }

        var simpleProperties = candidates
            .Where(x => IsSimple(x.Property, document))
            .ToList();

        var selectedProperties = simpleProperties.Count > 0
            ? simpleProperties
            : candidates;

        foreach (var (name, property) in selectedProperties)
        {
            body[name] = IsSimple(property, document)
                ? Example(property) ?? Sample(property, document)
                : EmptyReference(property, document);
        }

        return (body, media.Key);
    }

    private static JsonNode? EmptyReference(JsonObject schema, JsonObject document)
    {
        schema = Resolve(schema, document);

        return SchemaType(schema) switch
        {
            "array" => new JsonArray(),
            "object" => new JsonObject(),
            _ when schema["properties"] is JsonObject => new JsonObject(),
            _ => null
        };
    }

    private static bool IsSimple(JsonObject schema, JsonObject document)
    {
        schema = Resolve(schema, document);

        return SchemaType(schema) is "string" or "integer" or "number" or "boolean" ||
               SchemaType(schema) == "array" &&
               schema["items"] is JsonObject items &&
               IsSimple(items, document);
    }

    private static JsonNode? Sample(JsonObject? schema, JsonObject document)
    {
        if (schema == null)
        {
            return JsonValue.Create("Sample");
        }

        schema = Resolve(schema, document);

        if (Example(schema) is { } example)
        {
            return example;
        }

        if (schema["default"] is JsonNode defaultValue)
        {
            return defaultValue.DeepClone();
        }

        if (schema["enum"] is JsonArray enums && enums.Count > 0)
        {
            return enums[Random.Shared.Next(enums.Count)]?.DeepClone();
        }

        return SchemaType(schema) switch
        {
            "integer" => JsonValue.Create(Random.Shared.Next(1, 101)),
            "number" => JsonValue.Create(Math.Round(Random.Shared.NextDouble() * 99 + 1, 2)),
            "boolean" => JsonValue.Create(Random.Shared.Next(2) == 1),
            "string" => JsonValue.Create(RandomString(Text(schema["format"]))),
            "array" => new JsonArray(),
            "object" => new JsonObject(),
            _ => JsonValue.Create("Sample")
        };
    }

    private static string RandomString(string? format) => format switch
    {
        "uuid" => Guid.NewGuid().ToString(),
        "date" => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd"),
        "date-time" => DateTime.UtcNow.ToString("O"),
        "email" => $"user@example.com",
        "uri" or "url" => "https://example.com",
        _ => $"Sample"
    };

    private static JsonNode? Example(JsonObject source)
    {
        if (source["example"] is JsonNode example)
        {
            return example.DeepClone();
        }

        if (source["examples"] is JsonObject examples)
        {
            foreach (var item in examples)
            {
                if (item.Value is JsonObject value && value["value"] is JsonNode sample)
                {
                    return sample.DeepClone();
                }
            }
        }

        return null;
    }

    private static JsonObject Resolve(JsonObject source, JsonObject document)
    {
        var reference = Text(source["$ref"]);

        if (reference == null || !reference.StartsWith("#/"))
        {
            return source;
        }

        JsonNode? target = document;

        foreach (var part in reference[2..].Split('/'))
        {
            var key = part.Replace("~1", "/").Replace("~0", "~");
            target = target is JsonObject obj ? obj[key] : null;
        }

        if (target is not JsonObject referenced)
        {
            return source;
        }

        var result = (JsonObject)referenced.DeepClone();

        foreach (var property in source)
        {
            if (property.Key != "$ref")
            {
                result[property.Key] = property.Value?.DeepClone();
            }
        }

        return result;
    }

    private static string? SchemaType(JsonObject schema)
    {
        if (Text(schema["type"]) is { } type)
        {
            return type;
        }

        if (schema["type"] is JsonArray types)
        {
            return types.Select(Text).FirstOrDefault(x => x != null && x != "null");
        }

        return null;
    }

    private static string? Text(JsonNode? node)
    {
        return node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
    }

    private static bool IsTrue(JsonNode? node)
    {
        return node is JsonValue value && value.TryGetValue<bool>(out var result) && result;
    }

    private static string VariableValue(JsonNode? value)
    {
        return value is JsonValue scalar && scalar.TryGetValue<string>(out var text) ? text : value?.ToJsonString() ?? "Sample";
    }

    private static string UniqueName(string source, HashSet<string> used)
    {
        string name = NameRegex().Replace(source, "_");

        if (string.IsNullOrEmpty(name))
        {
            name = "value";
        }

        if (char.IsDigit(name[0]))
        {
            name = "_" + name;
        }

        var result = name;
        var suffix = 2;

        while (!used.Add(result))
        {
            result = name + suffix++;
        }

        return result;
    }
}
