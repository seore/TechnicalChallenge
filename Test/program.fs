open SqlBuilder.Types
open SqlBuilder.Query
open SqlBuilder.Renderer

let example1 =
    from "Events"
    |> innerJoin "Events" "Id" "EventAttendee" "EventId"
    |> innerJoin "EventAttendee" "AttendeeId" "Attendee" "Id"
    |> where (Or(Eq("Attendee", "Name", "bob"), Eq("Events", "Important", 1)))
    |> build

let example2 =
    fromAs "Customers" "c"
    |> selectAs "Customers" "FirstName" "First"
    |> selectAs "Customers" "LastName"  "Last"
    |> select   "Customers" "Email"
    |> where (Gt("Customers", "Age", 18))
    |> build

let example3 =
    from "Orders"
    |> select "Orders" "OrderId"
    |> select "Orders" "Total"
    |> leftOuterJoin "Orders" "CustomerId" "Customers" "Id"
    |> where (And(Eq("Orders", "Status", "Pending"), Gt("Orders", "Total", 100)))
    |> build

let example4 =
    from "Products"
    |> innerJoin "Products" "CategoryId" "Categories" "Id"
    |> build

[<EntryPoint>]
let main _ =
    printfn "=== Example 1 ===\n%s\n" example1
    printfn "=== Example 2 ===\n%s\n" example2
    printfn "=== Example 3 ===\n%s\n" example3
    printfn "=== Example 4 ===\n%s\n" example4
    0