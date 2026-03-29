using WikidataClient;

// ── 1. Default client (English, 30 s timeout) ──────────────────────────────
var client = new WikidataClient.WikidataClient();

// ── 2. Or customise ────────────────────────────────────────────────────────
// var client = new WikidataClient.WikidataClient(new WikidataClientOptions
// {
//     Language    = "fr",
//     TimeoutSecs = 60,
//     UserAgent   = "MyApp/2.0 (https://myapp.example.com)"
// });

Console.WriteLine("=== Scientists from Germany ===");

WikidataItem[] scientists = await client.GetScientistsByCountryAsync("Q183", limit: 10);

foreach (var s in scientists)
{
    Console.WriteLine($"  [{s.Id}] {s.Label,-22}  born {s.BirthDate,-12}  {s.BirthPlace,-15}  {s.Occupation}");
}

Console.WriteLine();
Console.WriteLine("=== Search for 'Marie' ===");

WikidataItem[] searchResults = await client.SearchAsync("Marie", limit: 5);

foreach (var item in searchResults)
{
    Console.WriteLine($"  [{item.Id}] {item.Label}  —  {item.Description}");
}

Console.WriteLine();
Console.WriteLine("=== Fetch single entity Q7186 (Marie Curie) ===");

WikidataItem? curie = await client.GetByQidAsync("Q7186");

if (curie is not null)
{
    Console.WriteLine($"  Name:        {curie.Label}");
    Console.WriteLine($"  Description: {curie.Description}");
    Console.WriteLine($"  Born:        {curie.BirthDate} in {curie.BirthPlace}");
    Console.WriteLine($"  Occupation:  {curie.Occupation}");
    Console.WriteLine($"  URI:         {curie.Uri}");
}

Console.WriteLine();
Console.WriteLine("=== Raw SPARQL — G7 capitals ===");

const string sparql = """
    SELECT ?item ?itemLabel ?birthPlaceLabel WHERE {
      VALUES ?item { wd:Q30 wd:Q145 wd:Q183 wd:Q142 wd:Q38 wd:Q17 }
      ?item wdt:P36 ?capital .
      SERVICE wikibase:label {
        bd:serviceParam wikibase:language "en" .
        ?item    rdfs:label ?itemLabel .
        ?capital rdfs:label ?birthPlaceLabel .
      }
    }
""";

WikidataItem[] capitals = await client.RunSparqlAsync(sparql);

foreach (var c in capitals)
{
    Console.WriteLine($"  {c.Label,-20}  capital: {c.BirthPlace}");
}
