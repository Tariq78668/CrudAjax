# CrudAjax

A student list built with ASP.NET MVC 5. Students are added, edited and deleted with Ajax, so the page never reloads.

## Run it

You need Windows with Visual Studio 2022 or newer, the "ASP.NET and web development" workload and SQL Server LocalDB
(it comes with that workload).

1. Create the database:

   ```
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i database\create-database.sql
   ```

2. Open `CrudAjax.sln` in Visual Studio and press F5.

To use another SQL Server, change `data source` in the `StudentDataEntities` connection string in `AjaxCRUD/Web.config`.

## Layout

- `AjaxCRUD/Controllers/HomeController.cs`: the page and the four Ajax calls
- `AjaxCRUD/Scripts/app/students.js`: everything the page does in the browser
- `AjaxCRUD/Data`: the Entity Framework model, generated from the database
- `database/create-database.sql`: creates the database
