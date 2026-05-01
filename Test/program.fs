open SqlBuilder.Types
open SqlBuilder.Query
open SqlBuilder.Renderer

let test1 =
    from "Events"
    |> innerJoin "Events" "Id" "EventAttendee" "EventId"
    |> innerJoin "EventAttendee" "AttendeeId" "Attendee" "Id"
    |> where (Or(Eq("Attendee", "Name", "bob"), Eq("Events", "Important", 1)))
    |> build

let test2 =
    fromAs "Customers" "c"
    |> selectAs "Customers" "FirstName" "First"
    |> selectAs "Customers" "LastName"  "Last"
    |> select   "Customers" "Email"
    |> where (Gt("Customers", "Age", 18))
    |> build

let test3 =
    from "Orders"
    |> select "Orders" "OrderId"
    |> select "Orders" "Total"
    |> leftOuterJoin "Orders" "CustomerId" "Customers" "Id"
    |> where (And(Eq("Orders", "Status", "Pending"), Gt("Orders", "Total", 100)))
    |> build

let test4 =
    from "Products"
    |> innerJoin "Products" "CategoryId" "Categories" "Id"
    |> build

[<EntryPoint>]
let main _ =
    printfn "=== Test 1 ===\n%s\n" test1
    printfn "=== Test 2 ===\n%s\n" test2
    printfn "=== Test 3 ===\n%s\n" test3
    printfn "=== Test 4 ===\n%s\n" test4
    0