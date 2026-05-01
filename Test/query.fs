module SqlBuilder.Query

open SqlBuilder.Types

let from (table: string): Query = { 
    FromTable = table; 
    FromAlias = None; 
    Columns = []; 
    Joins = []; 
    Where = None 
}

let fromAs (table: string) (alias: string): Query = {
    from table with FromAlias = Some alias 
}

let select (table: string) (column: string) (q: Query): Query = { 
    q with Columns = q.Columns @ [{ 
        Table = table; 
        Name = column; 
        Alias = None 
    }] 
}

let selectAs (table: string) (column: string) (alias: string) (q: Query): Query = { 
    q with Columns = q.Columns @ [{ 
        Table = table; 
        Name = column; 
        Alias = Some alias 
    }] 
}

let innerJoin leftTable leftCol rightTable rightCol (q: Query): Query = { 
    q with Joins = q.Joins @ [{ 
        Type = Inner; 
        LeftTable = leftTable; 
        LeftColumn = leftCol; 
        RightTable = rightTable; 
        RightColumn = rightCol 
    }] 
}

let leftOuterJoin leftTable leftCol rightTable rightCol (q: Query): Query = { 
    q with Joins = q.Joins @ [{ 
        Type = LeftOuter; 
        LeftTable = leftTable; 
        LeftColumn = leftCol; 
        RightTable = rightTable; 
        RightColumn = rightCol 
    }] 
}

let where (condition: Condition) (q: Query) : Query = { 
    q with Where = Some condition
}