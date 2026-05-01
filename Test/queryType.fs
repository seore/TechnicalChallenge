module SqlBuilder.Types

type Column = { 
    Table: string
    Name: string
    Alias: string option 
}

type JoinType =
    | Inner
    | LeftOuter
    | RightOuter

type Join = { 
    Type: JoinType
    LeftTable: string
    RightTable: string
    LeftColumn: string
    RightColumn: string
}

type Condition =
    | Eq   of table: string * column: string * value: obj
    | Neq  of table: string * column: string * value: obj
    | Gt   of table: string * column: string * value: obj
    | Lt   of table: string * column: string * value: obj
    | Like of table: string * column: string * pattern: string
    | And  of Condition * Condition
    | Or   of Condition * Condition

type Query = { 
    FromTable: string
    FromAlias: string option
    Columns: Column list
    Joins: Join list
    Where: Condition option
}