namespace WikidataClient

open System

/// A single Wikidata entity returned by a query.
/// All fields are plain .NET types — no F# Option leaks to C# callers.
[<CLIMutable>]          // lets C# code use object initializers / EF-style binding
type WikidataItem = {
    /// Wikidata QID, e.g. "Q937"
    Id          : string
    /// Human-readable label in the requested language
    Label       : string
    /// Short description, e.g. "German-born theoretical physicist"
    Description : string
    /// ISO-8601 date string, e.g. "1879-03-14"
    BirthDate   : string
    /// Label of the birth place entity
    BirthPlace  : string
    /// Label of the occupation entity
    Occupation  : string
    /// Full Wikidata URI, e.g. "http://www.wikidata.org/entity/Q937"
    Uri         : string
}

/// Raw SPARQL binding row — kept internal; callers use WikidataItem.
type internal RawBinding = {
    Item             : string option
    ItemLabel        : string option
    Description      : string option
    BirthDate        : string option
    BirthPlaceLabel  : string option
    OccupationLabel  : string option
}

/// Options for configuring the client.
type WikidataClientOptions = {
    /// Override the SPARQL endpoint URL.
    EndpointUrl : string
    /// Language tag for labels, default "en".
    Language    : string
    /// HTTP User-Agent header (required by Wikidata policy).
    UserAgent   : string
    /// Request timeout in seconds, default 30.
    TimeoutSecs : int
}
with
    static member Default = {
        EndpointUrl = "https://query.wikidata.org/sparql"
        Language    = "en"
        UserAgent   = "WikidataClient-FSharp/1.0 (https://github.com/yourorg/WikidataClient)"
        TimeoutSecs = 30
    }
