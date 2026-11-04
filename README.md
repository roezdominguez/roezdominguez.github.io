# ApiTMCentral — Portfolio Edition

> **Demostración pública, reducida y reimplementada** de patrones arquitectónicos empleados en una plataforma empresarial privada. **No es el código completo ni un despliegue de producción.** No contiene credenciales, configuraciones reales, datos de clientes ni endpoints privados.

## Qué demuestra

- Orquestación de conversaciones multicanal con deduplicación por identificador externo.
- Transferencia entre atención automatizada y atención humana.
- Catálogo de herramientas por agente con control de permisos (allowlist).
- Ejecución de herramientas con resultados tipados, manejo de errores y trazabilidad.
- Registro de eventos y seguimiento de tareas empresariales (demostración en memoria).
- Separación conceptual entre API, aplicación, dominio e infraestructura.

## Arquitectura de la solución original (alto nivel)

La plataforma privada utiliza **ASP.NET Core / C#**, **SQL Server**, **PostgreSQL**, integraciones con **Salesforce**, **Shopify**, **WhatsApp Cloud API**, **Google Chat/Sheets**, además de interfaces web JSP/JavaScript y aplicaciones Android. La infraestructura incluye IIS, Apache como proxy inverso y Tomcat. Este repositorio no implementa esas conexiones: las reemplaza por datos y adaptadores de ejemplo.

```mermaid
flowchart TD
  A[Canales: web, mensajería y aplicaciones] --> B[API ASP.NET Core]
  B --> C[Servicio de conversaciones]
  C --> D[Orquestador de agente]
  D --> E[Registro de herramientas y permisos]
  E --> F[Adaptadores de ejemplo]
  D --> G[Eventos y tareas]
  F --> H[Datos simulados]
```

## Ejecutar

Requiere .NET 8 SDK. Desde `src/PortfolioDemo`:

```bash
dotnet run
```

Rutas de demostración:

- `GET /api/demo/overview`
- `GET /api/demo/tools?agent=logistics`
- `POST /api/demo/messages` con `{ "channel": "WEB_CHAT", "externalMessageId": "demo-001", "text": "Estado de mi envío" }`
- `POST /api/demo/tasks` con `{ "title": "Revisar entregas pendientes", "assignee": "Equipo de logística" }`
- `GET /api/demo/tasks`

Todos los datos son ficticios y se pierden al reiniciar el proceso. **No hay conexión real a OpenAI ni a sistemas corporativos.**

## Estructura

- `src/PortfolioDemo/Program.cs`: API y composición de dependencias.
- `src/PortfolioDemo/Contracts.cs`: contratos de entrada y salida.
- `src/PortfolioDemo/Services.cs`: orquestación de ejemplo, deduplicación, herramientas y tareas.
- `docs/ARQUITECTURA.md`: decisiones y límites del ejemplo.
- `docs/SEGURIDAD.md`: exclusiones, revisión antes de publicar.
- `docs/CASOS_DE_USO.md`: escenarios de negocio descritos sin información interna.

## Alcance y autoría

Este repositorio es una **adaptación educativa y de portfolio**, inspirada en una solución desarrollada en un contexto profesional. El código fue reescrito para mostrar capacidades sin publicar la implementación, configuraciones o datos propietarios. Los sistemas reales y sus marcas pertenecen a sus respectivos titulares.

## Próximos pasos

- Reemplazar almacenes en memoria por repositorios de prueba.
- Agregar pruebas unitarias y de integración.
- Incorporar métricas, observabilidad y un pipeline CI.

## Licencia

No se otorga licencia de uso del código original privado. El código de ejemplo de este repositorio se publica para evaluación técnica; ver `LICENSE`.
