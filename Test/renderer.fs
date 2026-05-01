module SqlBuilder.Renderer

open SqlBuilder.Types

let private renderValue (value: obj) =
    match value with
    | :? string as s -> sprintf "'%s'" s
    | :? bool   as b -> if b then "1" else "0"
    | null           -> "NULL"
    | _              -> string value

let private renderCol table name = sprintf "[%s].[%s]" table name

let rec private renderCondition cond =
    match cond with
    | Eq  (t, c, v) -> sprintf "%s = %s"     (renderCol t c) (renderValue v)
    | Neq (t, c, v) -> sprintf "%s <> %s"    (renderCol t c) (renderValue v)
    | Gt  (t, c, v) -> sprintf "%s > %s"     (renderCol t c) (renderValue v)
    | Lt  (t, c, v) -> sprintf "%s < %s"     (renderCol t c) (renderValue v)
    | Like(t, c, p) -> sprintf "%s LIKE '%s'" (renderCol t c) p
    | And (a, b)    -> sprintf "(%s AND %s)"  (renderCondition a) (renderCondition b)
    | Or  (a, b)    -> sprintf "(%s OR %s)"   (renderCondition a) (renderCondition b)

let private renderJoinType = function
    | Inner      -> "INNER JOIN"
    | LeftOuter  -> "LEFT OUTER JOIN"
    | RightOuter -> "RIGHT OUTER JOIN"

let build (query: Query) : string =
    let sb = System.Text.StringBuilder()

    let selectClause =
        if query.Columns.IsEmpty then "SELECT *"
        else
            query.Columns
            |> List.map (fun c ->
                let ref = renderCol c.Table c.Name
                match c.Alias with
                | Some a -> sprintf "%s AS [%s]" ref a
                | None   -> ref)
            |> String.concat ",\n       "
            |> sprintf "SELECT %s"

    sb.AppendLine(selectClause) |> ignore

    let fromClause =
        match query.FromAlias with
        | Some a -> sprintf "FROM   [%s] AS [%s]" query.FromTable a
        | None   -> sprintf "FROM   [%s]" query.FromTable
    sb.AppendLine(fromClause) |> ignore

    for join in query.Joins do
        sprintf "%s [%s] ON %s = %s"
            (renderJoinType join.Type)
            join.RightTable
            (renderCol join.LeftTable join.LeftColumn)
            (renderCol join.RightTable join.RightColumn)
        |> sb.AppendLine |> ignore

    match query.Where with
    | Some cond -> sb.AppendLine(sprintf "WHERE  %s" (renderCondition cond)) |> ignore
    | None -> ()

    sb.ToString().Trim()