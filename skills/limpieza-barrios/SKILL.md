---
name: limpieza-barrios
description: Criterios y procedimiento para limpiar y consolidar la tabla Barrios del sistema Colonia de Vacaciones (tabla legacy con 722 registros, mojibake, typos y variantes). Usar al normalizar barrios para el listado de transporte.
---

# Limpieza de la tabla Barrios

## Esquema
`ColoniaVacaciones.dbo.Barrios`: `Id int IDENTITY` (NO insertar Id explícito), `Nombre nvarchar(200) NOT NULL`, `Zona nvarchar NULL`, `Activo bit NOT NULL`.

## Problemas típicos del legado
1. **Basura sin letras**: `.`, `0`, `1`, `/2020`, `12/2020`, `2020`, `30/11/2019`.
2. **Mojibake**: `1Ã‚Âº`, `BÃ‚Âº`, `NTRA SEÃ?Â€˜ORA...` (bytes UTF-8 leídos como Latin-1).
3. **Prefijo `Bº` / `B°` / `BARRIO`**: quitarlo del nombre (`REPLACE`).
4. **Typos**: `SAN FERNADO`, `EJERCITO AREGNTINO`, `AEROPUESRTO`, `VILLA DDEL CARMEN`, `CAMPO CONTERAS`, `LOS ALOMOS`.
5. **Variantes/duplicados del mismo barrio**: `MARIANO MORENO 1 AMP.` / `1° AMP.` / `1º AMPL.` / `1 AMP`, `25 DE MAYO AMP.` / `AMPLIACION 25 DE MAYO`, `SIGLO XIX` / `SIGLO 19` / `SIGLOXIX`.
6. **Sectores reales distintos** (NO borrar sin confirmar): `LA BANDA`, `SUR`, `DUPLEX`, `IPVU`, `CGT`, `SEC. BELEN`, `VIEJO`, `CAMINO A LA COSTA`, `VIRGEN DE GUADALUPE`.

## Convención de nombres
- Base: `NOMBRE` (ej. `BORGES`).
- Ampliación: `NOMBRE AMP.` (ej. `BORGES 1º AMPL.`, `CAMPO CONTRERAS AMP.`, `VINALAR AMP.`).
- Sub-sector real: `NOMBRE <detalle>` (ej. `LOS FLORES 200 VIV.`, `SIGLO XXI DUPLEX`, `VINALAR SECTOR IPVU`).

## Procedimiento
1. **Contar y ver**: `SELECT COUNT(*) FROM Barrios;` y agrupar por primera palabra:
   ```sql
   SELECT TOP 15 SUBSTRING(Nombre,1,CHARINDEX(' ',Nombre+' ')-1) AS Primera, COUNT(*) AS Cant
   FROM Barrios GROUP BY SUBSTRING(Nombre,1,CHARINDEX(' ',Nombre+' ')-1) HAVING COUNT(*)>3 ORDER BY Cant DESC;
   ```
2. **Mostrar el grupo** con `Id` y `Nombre`, y proponer **una base + una ampliación** por barrio.
3. **Ejecutar por lotes** con `DELETE ... WHERE Id IN (...)` y `UPDATE ... SET Nombre = '<canónico>' WHERE Id = ...`.
4. **Verificar duplicados exactos**:
   ```sql
   SELECT COUNT(*) FROM (SELECT Nombre FROM Barrios GROUP BY Nombre HAVING COUNT(*)>1) x;
   ```
   Si aparecen, borrar dejando `MIN(Id)`:
   ```sql
   DELETE FROM Barrios WHERE Id NOT IN (SELECT MIN(Id) FROM Barrios GROUP BY Nombre);
   ```
5. **Quitar prefijos** masivamente:
   ```sql
   UPDATE Barrios SET Nombre = LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(Nombre,'BARRIO',''),'B'+NCHAR(186),''),'B'+NCHAR(176),'')))
   WHERE Nombre LIKE '%BARRIO%' OR Nombre LIKE ('%B'+NCHAR(186)+'%') OR Nombre LIKE ('%B'+NCHAR(176)+'%');
   ```

## Precauciones
- **Nunca borrar masivamente sin confirmar** los Ids con el usuario (hay barrios reales con nombres parecidos).
- Verificar que el barrio **base exista** antes de dejar solo la ampliación (ej. `EJERCITO ARGENTINO` 205 + `EJERCITO ARGENTINO AMP.` 104).
- `LIKE` con `º`/`°`/`Ñ` puede fallar por encoding en `sqlcmd`: usar `NCHAR(186)` (º), `NCHAR(176)` (°), `NCHAR(209)` (Ñ).
- El `Id` es **identity**: insertar sin Id (`INSERT INTO Barrios (Nombre, Activo) VALUES (...)`).

## Estado alcanzado (2026-11)
- **722 → 468 barrios**, 0 duplicados exactos.
- Pendiente: `573 SAN FERNADO` (typo de SAN FERNANDO), `516 NUEVA AMPLIACION EJ. ARG`.
