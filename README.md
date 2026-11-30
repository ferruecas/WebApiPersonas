# WebApiPersonas

API REST construida en **ASP.NET Core** para la gestiÃ³n de personas (CRUD).

## CaracterÃ­sticas
- CRUD de personas: listado, consulta por id, creaciÃ³n y actualizaciÃ³n (PersonaController).
- Respuestas con envolvente estÃ¡ndar (cÃ³digo, mensaje, datos y timestamp) y manejo de errores con cÃ³digo 422.
- SeparaciÃ³n en capas: Controllers, DTO, Models y Service.
- Persistencia con **Entity Framework Core** sobre SQL Server (PruebaTecnicaContext).

## Stack
- C# / .NET (ASP.NET Core)
- Entity Framework Core
- SQL Server

## CÃ³mo ejecutar
1.  + "dotnet restore" + 
 +
2. Configura la cadena de conexiÃ³n Connection en WebApiPersonas/appsettings.json (usa valores de ejemplo; tu cadena local va en ppsettings.Development.json, que estÃ¡ ignorada).
3.  + "dotnet run" + 
 + 
La API queda disponible en el puerto configurado en Properties/launchSettings.json.

## Estructura
- Controllers/ - Controladores REST
- DTO/ - Objetos de transferencia
- Models/ - Entidades y DbContext
- Service/ - LÃ³gica de negocio (IPersonaService)

## Relacionado
- [front-webapi-personas](https://github.com/ferruecas/front-webapi-personas) - Frontend React que consume esta API.