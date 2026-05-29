# CONVENTIONS.md — Reglas de desarrollo

## Regla general

Este repositorio maneja **dos modos de escritura de código** según lo que solicite la tarea:

---

### Modo 1: Código Legacy (cuando se pida explícitamente)

- Escribir código que **funcione**, pero que contenga malas prácticas a propósito.
- **No agregar comentarios dentro de funciones/métodos**.
- Nombrar variables y métodos de forma deficiente intencionalmente.
- Mezclar responsabilidades en una sola clase/método.
- Acoplar dependencias directamente (new, static calls).
- Código difícil de testear.

> **Cuándo se usa:** cuando la tarea diga "agrega código legacy" o "código before" o "ejemplo de malas prácticas".

---

### Modo 2: Código de calidad (modo por defecto)

Cuando no se especifique nada, aplicar calidad SonarQube y Clean Code:

- **Código limpio y autodocumentado** (sin comentarios inline; el código debe explicarse solo).
- **Nombres significativos** tanto en métodos, clases, variables y parámetros (evitar `data`, `info`, `temp`, `doStuff`, etc.).
- **Métodos pequeños** (ideal < 20 líneas, una sola responsabilidad por método).
- **Principios SOLID** aplicados:
  - SRP: cada clase/método tiene una única responsabilidad.
  - OCP: abierto a extensión, cerrado a modificación.
  - LSP: subtipos deben ser sustituibles por sus tipos base.
  - ISP: interfaces específicas y pequeñas.
  - DIP: depender de abstracciones, no de concreciones.
- **Inyección de dependencias** en lugar de `new` directo.
- **Manejo de errores** con excepciones específicas, no `Exception` genérico.
- **Tests unitarios** cuando aplique (xUnit + Moq).
- **Cobertura de casos borde** (nulls, colecciones vacías, valores límite).
- **Sin código duplicado** (DRY).
- **Sin variables/parámetros no utilizados**.
- **Async/await** cuando haya operaciones I/O.
- **Métodos que devuelvan `Task` o `Task<T>`** nombrados con sufijo `Async`.

> **Cuándo se usa:** por defecto, a menos que se indique explícitamente "modo legacy" o "código before".

---

## Recordatorio importante

- **No refactorizar** código dentro de `SolidPrinciples/Before/` a menos que la tarea lo pida explícitamente.
- Si se pide crear código "before", colocarlo en `SolidPrinciples/Before/`.
- Si se pide crear código "after" o "solución", colocarlo en `SolidPrinciples/After/`.
- Para nuevas secciones de patrones/arquitecturas, crear carpetas paralelas siguiendo el mismo esquema `Before/After/`.
- No incluir comentarios en el código a menos que sea estrictamente necesario para entender el ejemplo educativo.
