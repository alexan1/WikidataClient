module internal WikidataClient.SparqlProvider

open FSharp.Data

// ── Type Provider ──────────────────────────────────────────────────────────
// JsonProvider reads the sample at *compile time* and generates typed
// accessors for every field. The EmbeddedResource in the .fsproj ensures the
// JSON ships with the DLL but is only needed at build time for inference.
//
// If you add new SELECT columns, add matching fields to wikidata-sample.json
// and rebuild — the provider will pick them up automatically.

[<Literal>]
let private SampleJson = """
{
  "head": {
    "vars": ["item","itemLabel","birthDate","birthPlaceLabel","occupation","occupationLabel","description"]
  },
  "results": {
    "bindings": [
      {
        "item":            { "type": "uri",     "value": "http://www.wikidata.org/entity/Q937" },
        "itemLabel":       { "type": "literal", "xml:lang": "en", "value": "Albert Einstein" },
        "description":     { "type": "literal", "xml:lang": "en", "value": "German-born theoretical physicist" },
        "birthDate":       { "type": "literal", "datatype": "http://www.w3.org/2001/XMLSchema#dateTime", "value": "1879-03-14T00:00:00Z" },
        "birthPlaceLabel": { "type": "literal", "xml:lang": "en", "value": "Ulm" },
        "occupation":      { "type": "uri",     "value": "http://www.wikidata.org/entity/Q901" },
        "occupationLabel": { "type": "literal", "xml:lang": "en", "value": "physicist" }
      },
      {
        "item":            { "type": "uri",     "value": "http://www.wikidata.org/entity/Q1035" },
        "itemLabel":       { "type": "literal", "xml:lang": "en", "value": "Charles Darwin" },
        "description":     { "type": "literal", "xml:lang": "en", "value": "English naturalist and biologist" },
        "birthDate":       { "type": "literal", "datatype": "http://www.w3.org/2001/XMLSchema#dateTime", "value": "1809-02-12T00:00:00Z" },
        "birthPlaceLabel": { "type": "literal", "xml:lang": "en", "value": "Shrewsbury" },
        "occupation":      { "type": "uri",     "value": "http://www.wikidata.org/entity/Q864503" },
        "occupationLabel": { "type": "literal", "xml:lang": "en", "value": "biologist" }
      }
    ]
  }
}
"""

// The generated type — use WikidataSparql.Parse(json) to get typed bindings.
type WikidataSparql = JsonProvider<SampleJson>

/// Map a raw typed binding to our internal RawBinding record.
let toRawBinding (b: WikidataSparql.Binding) : RawBinding = {
    Item            = b.Item            |> Option.map (fun x -> x.Value)
    ItemLabel       = b.ItemLabel       |> Option.map (fun x -> x.Value)
    Description     = b.Description     |> Option.map (fun x -> x.Value)
    BirthDate       = b.BirthDate       |> Option.map (fun x -> x.Value.Split('T').[0])
    BirthPlaceLabel = b.BirthPlaceLabel |> Option.map (fun x -> x.Value)
    OccupationLabel = b.OccupationLabel |> Option.map (fun x -> x.Value)
}

/// Convert internal RawBinding to public WikidataItem (no Options exposed).
let toWikidataItem (r: RawBinding) : WikidataItem =
    let uri = r.Item |> Option.defaultValue ""
    {
        Id          = uri.Split('/') |> Array.last
        Uri         = uri
        Label       = r.ItemLabel       |> Option.defaultValue ""
        Description = r.Description     |> Option.defaultValue ""
        BirthDate   = r.BirthDate       |> Option.defaultValue ""
        BirthPlace  = r.BirthPlaceLabel |> Option.defaultValue ""
        Occupation  = r.OccupationLabel |> Option.defaultValue ""
    }
