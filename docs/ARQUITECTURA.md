# Arquitectura — decisiones técnicas

## Motivación

El objetivo de la plataforma privada es integrar procesos operativos, mensajería, atención al cliente y agentes IA sin acoplar cada canal a las bases de datos o a las APIs de terceros.

## Capas

1. **Presentación/API:** autenticación, endpoints y contratos.
2. **Aplicación:** orquestación de conversaciones, estados, asignaciones y herramientas.
3. **Dominio:** conceptos como conversación, mensaje, tarea, estado y permiso.
4. **Infraestructura:** persistencia, proveedores externos, mensajería y workers.

## Decisiones importantes

- La deduplicación se realiza por identificador externo y canal.
- La herramienta se autoriza por identidad del agente, no por instrucciones del prompt.
- Los resultados de herramientas mantienen su indicador real de éxito o fracaso.
- Una tarea de negocio y un intento técnico son conceptos distintos.
- El historial de mensajes y los eventos operativos pueden tener almacenes separados.

## Diferencias con producción

Este ejemplo usa almacenamiento en memoria y respuestas simuladas. La implementación original tiene más integraciones, servicios y reglas operativas. No se incluyen mapeos reales de bases de datos, consultas Salesforce, URLs internas, lógica comercial ni credenciales.
