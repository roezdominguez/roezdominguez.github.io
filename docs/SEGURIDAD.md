# Seguridad y publicación

Este repositorio se construyó como **código de ejemplo nuevo**, no como una copia parcial de la API privada. Se excluyeron expresamente:

- Credenciales JSON de cuentas de servicio y OAuth.
- Cadenas de conexión, tokens, certificados, archivos `.enc` y claves.
- Direcciones IP, dominios, correos, IDs de cuentas y rutas internas.
- SQL y SOQL reales, nombres de clientes, datos personales y reglas comerciales.
- Archivos de configuración originales y documentación interna.

## Antes de publicar

1. Confirmar que tenés derecho a divulgar la arquitectura y los ejemplos.
2. Ejecutar una búsqueda de secretos en el árbol **y en el historial Git**.
3. Revisar manualmente nombres propios, URLs, comentarios y capturas.
4. Crear un repositorio nuevo y limpio: **no copiar el `.git` del proyecto privado**.
5. Usar una herramienta como `gitleaks` o `trufflehog` sobre el repositorio antes de subirlo.
6. No publicar volcados de BD ni logs reales.

**Nota:** Un archivo cifrado no es automáticamente apropiado para un repositorio público. La clave de descifrado y el origen de los datos deben permanecer fuera del repositorio.
