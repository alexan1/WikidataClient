namespace WikidataClient

open System
open System.Threading
open System.Threading.Tasks
open WikidataQuery

/// <summary>
/// Client for querying Wikidata via SPARQL.
/// Fully usable from C# — all methods return <see cref="Task{T}"/>,
/// results are plain .NET arrays of <see cref="WikidataItem"/>.
/// </summary>
type WikidataClient(options: WikidataClientOptions) =

    /// Create a client with default options (English, 30 s timeout).
    new() = WikidataClient(WikidataClientOptions.Default)

    /// <summary>
    /// Find scientists who are citizens of the given country.
    /// </summary>
    /// <param name="countryQid">Wikidata QID of the country, e.g. "Q183" for Germany.</param>
    /// <param name="limit">Maximum number of results (default 20).</param>
    /// <param name="ct">Cancellation token.</param>
    member _.GetScientistsByCountryAsync
        (countryQid: string,
         ?limit: int,
         ?ct: CancellationToken) : Task<WikidataItem[]> =

        let limit = defaultArg limit 20
        let ct    = defaultArg ct CancellationToken.None
        let sparql = scientistsByCountry options.Language countryQid limit

        runQuery options sparql ct
        |> Async.StartAsTask

    /// <summary>
    /// Search for entities whose label contains <paramref name="text"/>.
    /// </summary>
    member _.SearchAsync
        (text: string,
         ?limit: int,
         ?ct: CancellationToken) : Task<WikidataItem[]> =

        let limit = defaultArg limit 20
        let ct    = defaultArg ct CancellationToken.None
        let sparql = searchByLabel options.Language text limit

        runQuery options sparql ct
        |> Async.StartAsTask

    /// <summary>
    /// Fetch a single entity by its Wikidata QID.
    /// Returns <c>null</c> if not found.
    /// </summary>
    member _.GetByQidAsync
        (qid: string,
         ?ct: CancellationToken) : Task<WikidataItem> =

        let ct = defaultArg ct CancellationToken.None
        let sparql = entityByQid options.Language qid

        async {
            let! items = runQuery options sparql ct
            return items |> Array.tryHead |> Option.toObj
        }
        |> Async.StartAsTask

    /// <summary>
    /// Execute an arbitrary SPARQL SELECT query.
    /// Results are mapped to <see cref="WikidataItem"/> on a best-effort basis
    /// (fields that match the known column names are populated).
    /// </summary>
    member _.RunSparqlAsync
        (sparql: string,
         ?ct: CancellationToken) : Task<WikidataItem[]> =

        let ct = defaultArg ct CancellationToken.None
        runQuery options sparql ct
        |> Async.StartAsTask
