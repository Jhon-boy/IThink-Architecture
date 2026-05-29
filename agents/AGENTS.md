# AGENTS.md — IThink-Architecture

## Objetivo del repositorio

Repositorio educativo enfocado en **repasar y practicar arquitectura de software de manera práctica**. Contiene ejemplos de código legacy (código "before" con malas prácticas) que deben ser transformados en código limpio, aplicando:

- **Principios SOLID** (Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion)
- **Patrones de diseño** (GoF, patrones arquitectónicos)
- **Clean Code** y buenas prácticas
- **Calidad de código** (estilo SonarQube: nombres significativos, métodos pequeños, sin comentarios inline, cobertura de tests)

Se pasa de "código que funciona" a "código mantenible, testeable y escalable".

## Estructura del proyecto

```
IThink-Architecture.sln
IThink-Architecture/                  # Single web project (net8.0)
├── Program.cs                        # Entrypoint de la app
├── Controllers/
├── SolidPrinciples/Before/           # Código legacy (NO refactorizar a menos que se pida)
├── SolidPrinciples/After/            # Código refactorizado (SOLID aplicado)
├── Properties/
└── appsettings*.json
```

- Proyecto único .NET 8 ASP.NET Core Web API con Swagger.
- `Nullable` enable + `ImplicitUsings` enable.
- Namespace raíz: `IThink_Architecture` (guion bajo, no punto).

## Ramas activas

- `Sprint001_SOLID` — rama principal de desarrollo actual.

## Comandos útiles

```powershell
dotnet restore                    # Restaurar dependencias
dotnet build                      # Compilar
dotnet run --project IThink-Architecture  # Ejecutar
dotnet publish -c Release -o out  # Publicar
```

## Testing

No hay proyecto de tests creado aún. Si se requieren, crear un proyecto xUnit que referencie al proyecto principal.

## Convenciones importantes

- El código en `SolidPrinciples/Before/` es **deliberadamente no óptimo**. No refactorizarlo a menos que la tarea lo solicite explícitamente.
- Las soluciones refactorizadas van en `SolidPrinciples/After/`, replicando la estructura de `Before/`.
- Al agregar ejemplos para otros principios o patrones, seguir la misma estructura: `Before/` (legacy) → `After/` (solución).
- Este archivo es la fuente de verdad para sesiones de OpenCode. Leerlo siempre antes de trabajar.
