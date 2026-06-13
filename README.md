# 🏆 Sistema de Quinielas de Fútbol

Sistema completo de quinielas de fútbol desarrollado con **ASP.NET Core MVC** y **Entity Framework Core**.

## 📋 Descripción

Aplicación para gestionar quinielas de fútbol donde usuarios pueden:
- 🎯 Realizar pronósticos sobre partidos
- 📊 Obtener puntos según su precisión
- 🏅 Ver su posición en los rankings
- 📈 Consultar estadísticas detalladas

## 🏗️ Modelo de Dominio

### Entidades Principales

#### **Usuario**
- Identificador único
- Nombre y email
- Pronósticos realizados
- Participación en quinielas

#### **Quiniela**
- Agrupación de partidos
- Usuarios participantes
- Fechas de inicio y fin
- Estados: Pendiente, Activa, Finalizada, Cancelada

#### **Partido**
- Equipos local y visitante
- Goles registrados
- Fecha del partido
- Estados: Pendiente, Jugado, Suspendido, Aplazado
- Método para calcular resultado

#### **Pronóstico**
- Relación Usuario ↔ Partido
- Goles pronosticados
- Puntos calculados automáticamente
- **Sistema de puntuación:**
  - ✅ **3 puntos**: Resultado exacto (goles correctos)
  - ✅ **1 punto**: Acertó ganador o empate
  - ❌ **0 puntos**: Falló el pronóstico

#### **QuinielaUsuario**
- Tabla de unión Usuario ↔ Quiniela
- Estadísticas: puntos, aciertos, fallos
- Posición en el ranking

## 🎯 Características Principales

### 📊 Cálculo de Puntos

```csharp
public int CalcularPuntos()
{
    // 3 puntos: Resultado exacto
    if (Partido.GolesLocal == GolesLocalPronosticado && 
        Partido.GolesVisitante == GolesVisitantePronosticado)
        return 3;

    // 1 punto: Acertó el resultado
    if (ObtenerResultado() == ObtenerResultadoPronosticado())
        return 1;

    return 0; // Sin acierto
}
```

### 📊 Ranking con LINQ

Consulta optimizada que genera el ranking ordenado por:
1. Puntos totales (descendente)
2. Aciertos exactos (descendente)
3. Aciertos de resultado (descendente)

```csharp
public async Task<List<RankingDto>> ObtenerRankingQuinielaAsync(int quinielaId)
{
    var ranking = await _context.QuinielaUsuarios
        .Where(qu => qu.QuinielaId == quinielaId)
        .Include(qu => qu.Usuario)
        .OrderByDescending(qu => qu.PuntosTotales)
        .ThenByDescending(qu => qu.AciertosExactos)
        .ThenByDescending(qu => qu.AciertosResultado)
        .Select((qu, index) => new RankingDto
        {
            Posicion = index + 1,
            NombreUsuario = qu.Usuario.Nombre,
            PuntosTotales = qu.PuntosTotales,
            ...
        })
        .ToListAsync();
    return ranking;
}
```

## 📁 Estructura de Proyecto

```
Models/
├── Usuario.cs
├── Quiniela.cs
├── Partido.cs
├── Pronostico.cs
└── QuinielaUsuario.cs

Services/
├── PronosticoService.cs      # Gestión de pronósticos
└── RankingService.cs          # Rankings y estadísticas

Data/
└── ApplicationDbContext.cs    # DbContext de EF Core
```

## 🛠️ Servicios Disponibles

### PronosticoService

- **CrearPronosticoAsync()** - Crear nuevo pronóstico
- **EvaluarPronosticosPartidoAsync()** - Evaluar pronósticos tras finalizar partido
- **EvaluarPronosticosQuinielaAsync()** - Evaluar toda una quiniela
- **ObtenerPronosticoAsync()** - Obtener pronóstico específico
- **ObtenerPronosticosUsuarioQuinielaAsync()** - Todos los pronósticos de un usuario

### RankingService

- **ObtenerRankingQuinielaAsync()** - Ranking completo
- **ObtenerRankingPorPeriodoAsync()** - Ranking filtrado por periodo
- **ObtenerTopUsuariosAsync()** - Top N usuarios
- **ObtenerPosicionUsuarioAsync()** - Posición de un usuario
- **ObtenerEstadisticasQuinielaAsync()** - Estadísticas generales
- **ActualizarPosicionesRankingAsync()** - Actualizar caché de posiciones

## 💾 Base de Datos

### Índices Optimizados

- `IX_Pronostico_UsuarioId_PartidoId` - Índice único para evitar duplicados
- `IX_QuinielaUsuario_QuinielaId_UsuarioId` - Índice único para participaciones
- `IX_QuinielaUsuario_PuntosTotales` - Índice para optimizar rankings

### Relaciones

- Eliminación en cascada configurada
- Restricciones de integridad referencial
- Foreign keys en todas las relaciones

## 🚀 Ejemplo de Uso

### 1. Crear pronóstico

```csharp
var pronosticoService = new PronosticoService(context);
var pronostico = await pronosticoService.CrearPronosticoAsync(
    usuarioId: "user123",
    partidoId: 45,
    golesLocalPronosticado: 2,
    golesVisitantePronosticado: 1
);
```

### 2. Finalizar partido y evaluar

```csharp
// Actualizar resultado del partido
partido.Estado = EstadoPartido.Jugado;
partido.GolesLocal = 2;
partido.GolesVisitante = 1;
await context.SaveChangesAsync();

// Evaluar pronósticos
await pronosticoService.EvaluarPronosticosPartidoAsync(45);
```

### 3. Obtener ranking

```csharp
var rankingService = new RankingService(context);
var ranking = await rankingService.ObtenerRankingQuinielaAsync(quinielaId: 5);

foreach (var item in ranking)
{
    Console.WriteLine($"{item.Posicion}. {item.NombreUsuario} - {item.PuntosTotales} pts");
}
```

### 4. Obtener estadísticas

```csharp
var stats = await rankingService.ObtenerEstadisticasQuinielaAsync(quinielaId: 5);

Console.WriteLine($"Participantes: {stats.TotalParticipantes}");
Console.WriteLine($"Promedio aciertos: {stats.PromedioAciertos:P}");
Console.WriteLine($"Puntaje máximo: {stats.PuntajeMaximo}");
```

## 🔧 Instalación

### Requisitos
- .NET 6.0 o superior
- SQL Server (o ajustar connection string)
- Entity Framework Core

### Pasos

1. **Clonar repositorio**
   ```bash
   git clone https://github.com/ezesalas1980/asp-net-quinielas.git
   cd asp-net-quinielas
   ```

2. **Configurar conexión** en `appsettings.json`
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=QuinielaDb;Trusted_Connection=true;"
     }
   }
   ```

3. **Crear migración**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

4. **Aplicar migración**
   ```bash
   dotnet ef database update
   ```

5. **Ejecutar aplicación**
   ```bash
   dotnet run
   ```

## 📦 Dependencias

- `Microsoft.EntityFrameworkCore` - ORM
- `Microsoft.EntityFrameworkCore.SqlServer` - Proveedor SQL Server
- `Microsoft.EntityFrameworkCore.Tools` - Herramientas de migración

## ✨ Características del Modelo

✅ Relaciones uno a muchos y muchos a muchos
✅ Enums para estados
✅ Métodos de lógica de negocio en entidades
✅ DTOs para transferencia de datos
✅ Índices optimizados
✅ Eliminación en cascada segura
✅ Validaciones integrales
✅ Consultas LINQ optimizadas
✅ Estadísticas y rankings avanzados
✅ Documentación XML completa

## 📄 Validaciones

### Modelo Partido
- ✓ Equipos no vacíos y diferentes
- ✓ Fecha debe ser futura
- ✓ Solo registrar goles cuando estado = Jugado

### Modelo Pronóstico
- ✓ Usuario debe existir
- ✓ Pronóstico antes del partido
- ✓ Goles no negativos

### Modelo Quiniela
- ✓ Nombre requerido
- ✓ Fechas válidas
- ✓ Inicio debe ser futuro

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Para cambios importantes:
1. Fork el proyecto
2. Crea una rama (`git checkout -b feature/AmazingFeature`)
3. Commit cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto está bajo la licencia MIT.

## 👤 Autor

**Ezequiel Salas**
- GitHub: [@ezesalas1980](https://github.com/ezesalas1980)
- Email: [tu-email@example.com]

## 🎓 Aprendizajes Clave

- Diseño de modelos de dominio con Entity Framework Core
- Relaciones complejas en bases de datos
- Consultas LINQ avanzadas
- Patrones de servicio en ASP.NET Core
- Validaciones integrales
- Optimización de índices de base de datos

---

**Última actualización:** Junio 2026
