## Part 01 Partial View

- Helps avoid duplication
- Used for repeated UI like cards, navbar

Difference:
- View = full page
- Partial View = part of page


## Part 02 ViewBag vs ViewData

ViewBag:
- Dynamic
- Easy to use

ViewData:
- Dictionary
- Needs key

Both:
- Pass data from controller to view


## Part 03 TempData

- Used between requests
- Works with redirect
- Auto clears after read


## Part 04 Employee - Department Relationship

- One Department → Many Employees
- Navigation Property used
- Foreign Key: DepartmentId

Types:
- One-to-Many
- One-to-One
- Many-to-Many


## Part 05 Refactor CreateEmployee Action

- GET → show form
- POST → submit data

Model Binding:
- Automatically maps form data to object


## Part 06 Index & Details

- Index → list data
- Details → single item

Routing:
- Pass id in URL


## Part 07 Service Lifetime

Types:
- Transient → new every time
- Scoped → per request
- Singleton → one instance

Used in Dependency Injection


## Part 08 Search For Employee By Name

- Uses query string (?name=Ali)
- Filter data using LINQ
- Case-insensitive search