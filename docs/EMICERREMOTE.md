# EmiCerRemote

Portal web interno para expedir, instalar y renovar certificados WinRM en más de 100 servidores. FLIR Service Manager continúa como aplicación Windows para consultar y operar los equipos autorizados.

## Arquitectura propuesta

| Componente | Responsabilidad |
|---|---|
| Portal ASP.NET Core | Inventario CSV, preparación guiada, aprobaciones, expedición por lotes, estado por servidor y consulta de auditoría. |
| Base de datos persistente | Inventario, estado de los trabajos, huellas, números de serie, vencimientos y auditoría. |
| Proceso de expedición | Valida la CSR contra el registro aprobado, solicita la firma a Smallstep y entrega el certificado al asistente que se registró. Separa la expedición de la verificación WinRM desde la red de administración. |
| Smallstep en Ubuntu | CA firmante existente, con un perfil de expedición controlado y condicionado al inventario autorizado. |
| Asistente Windows para servidores | Genera la clave local, registra la VM con un código temporal, recibe el certificado, lo instala y vincula el listener. Su ejecución inicial puede distribuirse mediante un canal de administración existente y autorizado. |
| Asistente Windows para laptops | Instala o actualiza la confianza pública aprobada, comprueba revocación y prepara FLIR Service Manager. |

La vigencia objetivo de un certificado nuevo de VM es de 365 días. Se propone preparar la renovación 30 días antes como valor inicial configurable. El proceso registra el certificado emitido, verifica la nueva huella desde fuera y conserva una ruta de recuperación mediante el certificado anterior cuando siga vigente. Un simulacro de renovación se ejecuta de forma anticipada para probarlo sin esperar un año.

Las laptops del flujo actual usan los certificados públicos de la CA y las CRL. Su preparación y actualización se realizan con el asistente. Si se introduce autenticación con certificados de cliente, se documentará su ciclo de vida antes de habilitarla. Las CRL se actualizan según su propia vigencia.

## Desarrollo y despliegue

1. Desarrollar desde la estación de trabajo con control de versiones y revisión. Empaquetar el portal y sus dependencias con imágenes versionadas y un manifiesto Compose. Probar primero con una CA de pruebas y datos ficticios.
2. Usar Kiri como motor de pruebas local si su contexto admite las funciones de Compose que usa el proyecto. La instalación y versión concretas de Kiri se verifican antes de usarlo. Para el Ubuntu de producción, usar el motor de contenedores aprobado, con Docker Engine y Compose como primera opción.
3. Hacer una inspección por SSH de Ubuntu para confirmar versión y arquitectura, motor y contexto activos, almacenamiento, memoria, puertos, DNS interno, TLS y conectividad entre contenedores, Smallstep y la red de administración. Los puertos actuales de la CA y la publicación de CRL se conservan durante la introducción del portal. El portal se publica por una entrada HTTPS interna con un nombre DNS estable.
4. Con autorización, instalar Docker Engine y el complemento Compose únicamente si el motor aprobado no está instalado. Preparar almacenamiento persistente, respaldos, rutas de red y secretos administrados. Instalar la identidad de expedición restringida mediante el procedimiento acordado con el responsable de la CA.
5. Transferir o descargar las imágenes versionadas y desplegar por SSH o con el gestor de contenedores aprobado. Confirmar que el portal y los asistentes se conectan mediante HTTPS y que las VM ya configuradas conservan su acceso WinRM. SSH queda para administración técnica.
6. Para trasladar el portal a otro Ubuntu Server, restaurar inventario, auditoría y datos persistentes en el destino, reaprovisionar los secretos y comprobar la conectividad con Smallstep. Validar con un lote de prueba antes de cambiar el DNS interno. La CA se conserva en su ubicación o se traslada mediante un procedimiento PKI aprobado que preserve la cadena, la base de datos y las URLs de revocación.

La instalación de Docker, el despliegue del portal y la operación de los asistentes quedan pendientes. La primera entrega debe probar el recorrido completo desde el portal, con una VM autorizada y una laptop preparada desde cero, antes de ampliar a un lote.

## Alternativa sin contenedores

El portal también puede publicarse directamente en Ubuntu como servicio `systemd` con un usuario dedicado y una entrada HTTPS interna. Ambas opciones usan la API HTTPS de Smallstep y conservan su configuración, almacenamiento y publicación de CRL en el host. Para Compose, verificar desde el contenedor la ruta a la CA con su nombre o IP cubiertos por el certificado, el acceso a las CRL, los puertos publicados y las reglas de filtrado del host. Si añadir Docker al servidor de la CA requiere cambios de red que el entorno no admite, desplegar el portal como servicio nativo o en otro servidor autorizado.
