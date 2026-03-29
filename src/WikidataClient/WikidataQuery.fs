module internal WikidataClient.WikidataQuery

open System
open System.Net.Http
open System.Threading
open SparqlProvider

// ── HTTP ───────────────────────────────────────────────────────────────────

let private buildClient (opts: WikidataClientOptions) =
    let client = new HttpClient()
    client.Timeout <- TimeSpan.FromSeconds(float opts.TimeoutSecs)
    client.DefaultRequestHeaders.Add("User-Agent", opts.UserAgent)
    client.DefaultRequestHeaders.Add("Accept", "application/sparql-results+json")
    client

let fetchJson (opts: WikidataClientOptions) (sparql: string) (ct: CancellationToken) =
    async {
        use client = buildClient opts
        let encoded = Uri.EscapeDataString(sparql)
        let url = $"{opts.EndpointUrl}?query={encoded}"
        let! response = client.GetAsync(url, ct) |> Async.AwaitTask
        response.EnsureSuccessStatusCode() |> ignore
        let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
        return body
    }

// ── SPARQL templates ───────────────────────────────────────────────────────

/// Scientist query: humans whose occupation is a subclass of scientist (Q901),
/// filtered by country QID.
let scientistsByCountry (lang: string) (countryQid: string) (limit: int) = $"""
SELECT ?item ?itemLabel ?description ?birthDate ?birthPlaceLabel ?occupation ?occupationLabel WHERE {{
  ?item wdt:P31 wd:Q5 ;
        wdt:P106 ?occupation ;
        wdt:P27  wd:{countryQid} ;
        wdt:P569 ?birthDate ;
        wdt:P19  ?birthPlace .
  ?occupation wdt:P279* wd:Q901 .
  OPTIONAL {{ ?item schema:description ?description .
              FILTER(LANG(?description) = "{lang}") }}
  SERVICE wikibase:label {{
    bd:serviceParam wikibase:language "{lang}" .
    ?item        rdfs:label ?itemLabel .
    ?birthPlace  rdfs:label ?birthPlaceLabel .
    ?occupation  rdfs:label ?occupationLabel .
  }}
}}
ORDER BY ?birthDate
LIMIT {limit}
"""

/// Search for entities whose label matches a text pattern.
let searchByLabel (lang: string) (text: string) (limit: int) = $"""
SELECT ?item ?itemLabel ?description ?birthDate ?birthPlaceLabel ?occupationLabel WHERE {{
  ?item rdfs:label ?itemLabel .
  FILTER(LANG(?itemLabel) = "{lang}" && CONTAINS(LCASE(?itemLabel), LCASE("{text}")))
  OPTIONAL {{ ?item wdt:P569 ?birthDate . }}
  OPTIONAL {{ ?item wdt:P19 ?birthPlace .
              ?birthPlace rdfs:label ?birthPlaceLabel .
              FILTER(LANG(?birthPlaceLabel) = "{lang}") }}
  OPTIONAL {{ ?item wdt:P106 ?occupation .
              ?occupation rdfs:label ?occupationLabel .
              FILTER(LANG(?occupationLabel) = "{lang}") }}
  OPTIONAL {{ ?item schema:description ?description .
              FILTER(LANG(?description) = "{lang}") }}
}}
LIMIT {limit}
"""

/// Fetch a single entity by QID.
let entityByQid (lang: string) (qid: string) = $"""
SELECT ?item ?itemLabel ?description ?birthDate ?birthPlaceLabel ?occupationLabel WHERE {{
  BIND(wd:{qid} AS ?item)
  OPTIONAL {{ ?item wdt:P569 ?birthDate . }}
  OPTIONAL {{ ?item wdt:P19 ?birthPlace .
              ?birthPlace rdfs:label ?birthPlaceLabel .
              FILTER(LANG(?birthPlaceLabel) = "{lang}") }}
  OPTIONAL {{ ?item wdt:P106 ?occupation .
              ?occupation rdfs:label ?occupationLabel .
              FILTER(LANG(?occupationLabel) = "{lang}") }}
  OPTIONAL {{ ?item schema:description ?description .
              FILTER(LANG(?description) = "{lang}") }}
  SERVICE wikibase:label {{
    bd:serviceParam wikibase:language "{lang}" .
    ?item rdfs:label ?itemLabel .
  }}
}}
LIMIT 1
"""

// ── Execution helpers ──────────────────────────────────────────────────────

let runQuery (opts: WikidataClientOptions) (sparql: string) (ct: CancellationToken) =
    async {
        let! json = fetchJson opts sparql ct
        let parsed = WikidataSparql.Parse(json)
        return parsed.Results.Bindings
               |> Array.map (toRawBinding >> toWikidataItem)
    }
