# WikidataClient

An F# library that provides typed access to [Wikidata](https://www.wikidata.org) via its SPARQL endpoint.  
Fully consumable from **C#** — no F# knowledge required by callers.

## How it works

`FSharp.Data.JsonProvider` reads a sample SPARQL JSON response **at compile time** and generates
typed accessors for every field. This is the closest thing to a native Wikidata type provider: you
get compile-time safety and IntelliSense for query results without writing DTO classes by hand.

```
wikidata-sample.json   ←── compile-time schema
       ↓
  JsonProvider<…>      ←── F# type inference
       ↓
  WikidataItem[]       ←── clean .NET types exposed to C#
```

## Project structure

```
src/
  WikidataClient/
    Types.fs              — public domain types (WikidataItem, options)
    SparqlProvider.fs     — JsonProvider wiring + internal mapping
    WikidataQuery.fs      — SPARQL query builders + HTTP fetch
    WikidataClient.fs     — public API class (Task-based for C#)
    wikidata-sample.json  — compile-time schema sample
samples/
  CSharpConsole/
    Program.cs            — C# usage demo
```

## Quick start

```bash
dotnet build
dotnet run --project samples/CSharpConsole
```

## C# usage

```csharp
using WikidataClient;

var client = new WikidataClient();

// Built-in queries
WikidataItem[] scientists = await client.GetScientistsByCountryAsync("Q183", limit: 10);
WikidataItem[] results    = await client.SearchAsync("Marie Curie");
WikidataItem?  curie      = await client.GetByQidAsync("Q7186");

// Ad-hoc SPARQL
WikidataItem[] raw = await client.RunSparqlAsync("""
    SELECT ?item ?itemLabel WHERE {
      wd:Q183 wdt:P36 ?item .
      SERVICE wikibase:label { bd:serviceParam wikibase:language "en" . }
    }
""");
```

## Extending the schema

To add new SPARQL columns (e.g. `deathDate`):

1. Add the field to `wikidata-sample.json`
2. Add it to `Types.fs` (`WikidataItem` record)
3. Map it in `SparqlProvider.fs` (`toRawBinding` / `toWikidataItem`)
4. Add it to your SPARQL SELECT in `WikidataQuery.fs`
5. Rebuild — the JsonProvider picks up the new shape automatically

## Options

```csharp
var client = new WikidataClient(new WikidataClientOptions
{
    Language    = "fr",          // label language
    TimeoutSecs = 60,
    UserAgent   = "MyApp/1.0 (https://myapp.example.com; me@example.com)"
});
```

> **Note:** Wikidata's [query service policy](https://www.mediawiki.org/wiki/Wikidata_Query_Service/User_Manual#Query_limits)
> requires a descriptive `User-Agent`. Set it to something that identifies your app.
