# Encargo para Codex · Reestructuración visual de FLIR Service Manager

Actúa como desarrollador sénior de escritorio Windows y diseñador UX. Trabaja en el repositorio abierto. Implementa la reestructuración visual descrita abajo sobre la versión actual y documenta las reglas en DESIGN.md. Esta solicitud autoriza las fases visuales UI-0 a UI-6 dentro del alcance indicado. No autoriza avanzar en las fases funcionales de TIM. Entrega cambios reales en la interfaz, además de la documentación.

## Antes de editar

1. Lee las instrucciones aplicables, AGENTS.md, DESIGN.md, documentos de arquitectura y estado de Git. Respeta cambios locales. Localiza la solución, el ejecutable, los proyectos, el framework gráfico real, los recursos, las vistas y sus eventos o comandos. Conserva el stack y las convenciones. No asumas WPF, WinForms, Avalonia ni otra tecnología.
2. Comprueba qué existe en la rama actual. La referencia visual muestra pestañas de Huasca y Zempoala, acceso RDP por equipo, perfil Full-RDP, límite, verificación HTTPS, estados TLS y WinRM, filtros y tabla. Estos nombres son ejemplos. No codifiques servidores, direcciones, perfiles ni resultados de ejemplo.
3. Establece una línea base de compilación y pruebas locales seguras según el repositorio. Identifica errores preexistentes. Si ejecutar la aplicación contacta infraestructura, utiliza únicamente un entorno aislado ya disponible o revisión estática y documenta el límite.
4. En DESIGN.md incorpora una sección de diseño de la interfaz vigente con el contenido aplicable de la especificación incluida abajo. Si existe, integra sin borrar reglas, historia ni fases funcionales. Si existe DESING.md con el nombre mal escrito, revisa referencias y evita dos fuentes contradictorias. Usa DESIGN.md como documento canónico si las instrucciones locales lo permiten. Registra la matriz real de control anterior, archivo o símbolo, comando o evento, alcance, condición de habilitación, destino visual y prueba de paridad.
5. Presenta un resumen breve de lo encontrado y continúa con la implementación por fases dentro del alcance autorizado. Si una regla vinculante limita una parte, identifica la regla exacta, conserva esa parte y completa las demás compatibles.

## Límites de implementación

- Solo modifica presentación, composición de vistas, estilos, plantillas, recursos gráficos y estado visual local indispensable. Reutiliza controles y enlaces. Conserva identificadores usados por automatización y la vida útil de formularios, contextos y suscripciones. Evita duplicar eventos al mover o recrear controles.
- Mantén intactos lógica de negocio, servicios, persistencia, datos, contratos, configuraciones, credenciales, permisos, certificados, WinRM, RDP, procesos, tareas, tiempos de espera, orden de operaciones y comportamiento de Windows Update y FLIR. No cambies autenticación, confirmaciones, validaciones ni autorizaciones por sesión.
- No renombres producto, solución, ensamblados ni ejecutable. No agregues protocolos, conexiones embebidas, herencia, operaciones masivas, actualización automática, auditoría, nuevas preferencias persistentes o funciones de negocio. No agregues paquetes ni migres de framework.
- Las pestañas existentes son el punto de partida. Si el modelo solo admite una sesión activa, respeta esa restricción. No simules sesiones concurrentes. En cada acción verifica que el destinatario y el número de invocaciones sean idénticos a los anteriores.
- Si un cambio visual exige alterar comportamiento, deja el control operativo en su ubicación segura, ajusta su estilo y documenta la excepción. Si hay discrepancias entre la guía y el código, prevalecen las funciones comprobadas. No implementes maquetas con datos falsos en producción.

## Verificación y entrega

Tras cada fase revisa la diferencia, compila y ejecuta las pruebas seguras aplicables. Comprueba que una acción genere una sola invocación, cambiar de vista no dispare consultas nuevas, cancelar mantenga el valor original cuando así funcionaba y el resultado de un equipo nunca se atribuya a otro. Verifica el comportamiento antes y después en modo local y remoto mediante dobles de prueba existentes o inspección si no hay entorno aislado. No contactes producción ni ejecutes operaciones reales sobre servicios, Windows Update, certificados o sesiones RDP.

Al terminar, actualiza DESIGN.md con reglas, estado de fases, mapa real, fuentes de iconos y excepciones. Informa archivos modificados, framework detectado, controles reubicados, comprobaciones con resultado, limitaciones y pendientes. Adjunta capturas locales sin secretos si puedes producirlas. Distingue lo verificado por ejecución de lo revisado solo en código. No hagas commit ni push.

---

# Especificación visual que debes aplicar e integrar

# FLIR Service Manager · Diseño de la interfaz de escritorio

Especificación para integrar en DESIGN.md. Registrar allí la versión del proyecto revisada, el framework detectado y las excepciones comprobadas. Este documento regula exclusivamente la presentación. Las fases UI son independientes de las fases funcionales de TIM.

## 1. Estructura y alcance

El operador debe identificar el destino activo, encontrar la acción y leer el resultado sin cambiar de contexto. Respetar las etiquetas y el idioma actuales. Inspirarse en la organización de Royal TS sin copiar su identidad gráfica. Mantener el nombre y la marca actuales.

| Zona | Contenido y comportamiento |
|---|---|
| Menú superior | Archivo para exportación, Ver para paneles y tema, Administración para grupos y credenciales. Omitir menús vacíos. |
| Barra contextual | Acciones existentes del destino activo. Agrupar por alcance y separar con espacio. Mantener texto en acciones frecuentes y sensibles. |
| Explorador izquierdo | Grupos y equipos, con nombre e IP. Usar el modelo real. Si solo hay un filtro de grupo, conservarlo sobre la lista. Mostrar árbol solo cuando represente fielmente las relaciones existentes. |
| Pestañas principales | Una por equipo ya abierto en la modalidad actual. Etiqueta de equipo y marca de selección. Mantener orden y ciclo de vida existentes. |
| Centro | Cabecera breve de destino, navegación de vistas, filtros y tabla flexible. |
| Propiedades | Panel derecho bajo demanda para ajustes ya editables. Reutilizar diálogos existentes si tienen su propio ciclo de validación o guardado. |
| Actividad | Franja inferior para resultados, progreso y errores existentes. Conservar los avisos modales y confirmaciones originales. |
| Estado | Modalidad, destino y últimos estados disponibles. Evitar repetir mensajes largos. |

Pestañas principales responden a «¿en qué equipo estoy?». La navegación interna responde a «¿qué quiero revisar?». Ejemplo con Huasca activo y Zempoala abierto en segundo plano. Mostrar el nombre de Huasca, su IP y HTTPS/5986 tomados del modelo. En Servicios, dejar junto a la tabla Actualizar servicios, los filtros y las acciones que ya admita el servicio seleccionado. Abrir Propiedades solo cuando se necesite cambiar el perfil o el límite. Conservar la visibilidad de los requisitos de autorización.

## 2. Mapa de controles por verificar en el código

| Elemento visible | Destino de diseño | Condición de paridad |
|---|---|---|
| Ver panel, Ver resumen | Inicio o vista Resumen según su alcance real | Si abren contenidos diferentes, conservar ambos accesos diferenciados. |
| Cambiar modalidad | Selector o comando de modalidad junto al destino | Mantener el flujo local/remoto, sus pasos y validaciones. |
| Tema claro | Ver → Tema claro | Mantener ambos temas, su valor inicial y persistencia actual. |
| Grupo de servidores, equipos registrados | Explorador | Mantener filtro, orden, selección e IP. |
| Agregar servidor, editar grupos, quitar servidor | Cabecera del explorador y menú contextual | Conservar formularios, selección y confirmaciones. Separar Quitar. |
| Exportar servidores, gestionar credenciales | Archivo y Administración | Conservar alcance, formatos y diálogo original. |
| Pestañas y RDP | Pestañas de equipo y comando de conexión | Mover RDP a la barra únicamente si mantiene el destino y el acceso directo por equipo. En otro caso conservar un botón compacto por pestaña. |
| Perfil, límite en segundos y ayuda | Propiedades de conexión | Mantener alcance real, enlaces, edición, validaciones y momento de aplicación. Identificar si son globales. |
| Verificar certificado HTTPS | Diagnóstico o sección de conexión | Conservar disparo manual y resultado. No verificar por navegar. |
| TLS y WinRM | Estado compacto, con detalle en Diagnóstico | Diferenciar pendiente, consultado y error. Nunca inferir éxito. |
| Ver servicios, Actualizar servicios | Vista Servicios y comando destacado | Mantener la consulta bajo su disparador original. |
| Visibles, en ejecución, detenidos | Línea de recuento encima de la tabla | Conservar cálculo y guion cuando se desconoce. Sin filtros nuevos. |
| Grupo FLIR + Windows Update, Buscar servicio, Solo en ejecución | Una línea de filtros sobre la tabla | Conservar opciones, alcance y combinación de criterios. |
| Administrar Windows Update | Vista secundaria si el contenido es independiente, o sección desplegable propia | Conservar el servicio en los resultados existentes y respetar los permisos. |
| Tabla y acciones de servicio | Centro y barra contextual de la tabla | Conservar columnas, selección, ordenación y acciones existentes. |
| Estado de selección, ayuda, leyenda y errores | Pie de tabla, estado y actividad | Mantener los mensajes accesibles y el significado actual de cada color. |

Si hay otras funciones en el código, añadirlas al mapa. Si falta una, omitir su control. No crear pantallas vacías ni duplicar vistas con efectos al cargarse.

## 3. Pestañas, contexto y resultados

- Mantener una única fuente de verdad para el destino. Usar la identidad estable actual del equipo, nunca el texto, índice o IP como sustituto improvisado.
- Al cambiar de pestaña, el título, la selección, los comandos y los resultados deben corresponder al mismo destino. No conectar, consultar, validar certificados ni lanzar RDP por un cambio puramente visual.
- Mantener los filtros globales como globales y los individuales como individuales. Conservar desplazamiento y foco cuando el framework lo permita sin alterar selección ni disparar eventos de negocio.
- Si una respuesta tardía de A puede aparecer en B, documentar el riesgo y mantener la presentación segura anterior en esa parte. No rediseñar el transporte ni modificar la concurrencia en este trabajo.
- Respetar el comportamiento de cierre. No agregar botones de cierre, reconexión, división de vista o sesiones nuevas si no existen.
- Clic derecho y menú de más opciones reutilizan el mismo comando, destino y regla de habilitación. Evitar acciones sobre una fila distinta. Proporcionar acceso visible y por teclado. No añadir atajos operativos.
- Al inicio sin consulta, mostrar la instrucción existente para actualizar. Distinguir consulta vacía, filtro sin coincidencias, fallo y carga solo si el modelo ya expone esos estados. No mostrar «0» cuando el dato es desconocido.
- El panel de actividad presenta únicamente información ya producida. Si solo hay un mensaje actual, mostrarlo sin inventar historial, registro, marcas de tiempo ni auditoría. Nunca exponer secretos.

## 4. Sistema visual

Estilo de consola de escritorio compacta. Superficies planas, separadores de 1 unidad lógica, bordes discretos y un acento azul. Evitar paneles dentro de paneles, tarjetas decorativas, sombras fuertes, degradados e iconos multicolor. Centralizar recursos y reutilizar los temas actuales.

| Recurso semántico | Oscuro | Claro |
|---|---|---|
| Fondo | #111418 | #F4F6F8 |
| Explorador | #181C22 | #F0F3F6 |
| Superficie | #1D222A | #FFFFFF |
| Puntero encima | #272E38 | #E8EEF4 |
| Separador decorativo | #303844 | #D6DDE5 |
| Texto | #F1F5F9 | #17212D |
| Texto secundario | #A2ADBD | #475569 |
| Acento y foco | #38BDF8 | #075985 |
| Texto sobre acento | #082032 | #FFFFFF |
| Selección | #173C52 | #D9EEFC |
| Correcto | #4ADE80 | #166534 |
| Advertencia | #FBBF24 | #854D0E |
| Error | #F87171 | #B91C1C |
| Desconocido | #94A3B8 | #475569 |

Usar el color de estado junto con un símbolo y texto. Conservar las categorías reales del proyecto, incluso si agrupan detenido y transición. No reinterpretar la salud de un servicio. Respetar alto contraste del sistema. Verificar contraste de texto normal de al menos 4.5 a 1 y de indicadores esenciales y foco de al menos 3 a 1. Los separadores decorativos no sirven como único indicador de un campo.

| Componente | Medida inicial en unidades lógicas a 96 DPI |
|---|---|
| Texto de interfaz | Segoe UI Variable o Segoe UI, 13–14, encabezados 16–20 semibold |
| Datos técnicos | Cascadia Mono o Consolas para PID y fragmentos técnicos |
| Espaciado | 4, 8, 12, 16, 24. Radio 4–6 |
| Menú, herramientas, pestañas, estado | 32, 44, 36, 26 de alto |
| Explorador | 280 de ancho inicial, ajustable donde sea viable |
| Propiedades | 320–380, cerrado inicialmente |
| Actividad | 180–250 expandido, compacto en reposo |
| Filas, botones y campos | 32–36 de alto, ampliables según fuente y escala |

Adaptar a las unidades del framework. Evitar tamaños fijos que corten texto. El centro debe crecer primero. Con paneles plegados, aspirar a que la tabla ocupe al menos el 65 % de la altura del área central en 1920 × 1080. En ventanas pequeñas compactar etiquetas secundarias y mover acciones de baja frecuencia al menú de desbordamiento. Mantener visible el destino y accesible cada acción. Permitir desplazamiento horizontal de columnas cuando sea necesario.

### Botones y controles

- Primario con relleno de acento y texto contrastante. Uno por contexto, por ejemplo Actualizar servicios.
- Secundario plano, icono y texto. Borde discreto solo si facilita reconocer el control.
- Icono solo para acciones familiares de espacio reducido, con ayuda emergente y nombre accesible.
- Acciones sensibles con texto explícito y separación visual. Reservar rojo para error o riesgo. Mantener todas las confirmaciones.
- Definir normal, puntero encima, presionado, seleccionado, foco visible y deshabilitado. Respetar las condiciones de habilitación existentes.
- Pestaña activa con superficie seleccionada, subrayado de 2 unidades y texto destacado. Foco distinguible de selección. Encabezado de tabla discreto, filas compactas y alineación numérica para PID.
- Orden de tabulación coherente. Al cerrar un panel devolver el foco al control que lo abrió. Sin animaciones que retrasen la interacción.

## 5. Iconografía vectorial

Familia principal Lucide, estilo lineal monocromático. Davi Icons queda como alternativa puntual para un objeto especializado sin equivalente, solo si las reglas del repositorio permiten su uso y la fuente y licencia están verificadas. No mezclar dos familias para una misma acción.

Usar SVG local con viewBox 0 0 24 24, trazo 2, extremos y uniones redondos, relleno vacío salvo detalles originales. Tamaños 16 para árbol y tabla, 18 para menús y 20 para herramientas. Resolver currentColor mediante el recurso de primer plano del tema si el motor no lo interpreta. Respetar la proporción y el escalado. Evitar filtros, scripts, fuentes de iconos, recursos externos y red en ejecución.

| Uso | Identificador Lucide sugerido |
|---|---|
| Grupo y equipo | folder, server |
| Nuevo y editar | plus, pencil |
| Buscar y actualizar | search, refresh-cw |
| RDP y credencial | monitor, key-round |
| Propiedades y diagnóstico | settings-2, activity |
| Certificado | shield-check |
| Servicios y Windows Update | settings, download |
| Iniciar, detener, reiniciar | play, square, rotate-cw |
| Error y más acciones | circle-alert, ellipsis |

Verificar nombres en la versión elegida. Registrar origen, versión o commit, licencia y avisos aplicables. Fuentes candidatas [Lucide](https://github.com/lucide-icons/lucide) y [Davi Icons](https://github.com/2hjaito/davi-icons). Reutilizar el renderizador aprobado del proyecto. Si no admite SVG, convertir en compilación o preparación a geometrías vectoriales nativas cuando sea viable, comprobar fidelidad y conservar la fuente. Si no hay vía compatible sin dependencias nuevas, mantener texto o iconos actuales y registrar la limitación. No instalar un framework nuevo para dibujar iconos.

## 6. Fases de diseño y aceptación

| Fase | Entrega | Prueba de salida |
|---|---|---|
| UI-0 | Inventario real, línea base y mapa de comandos | Cada control tiene origen, alcance, destino, disparador y evidencia. |
| UI-1 | Recursos de tema, tipografía, botones e iconos piloto | Comprobar un botón, una fila, una pestaña y un icono en ambos temas y escalas. |
| UI-2 | Menús, explorador, barra y estado | Todos los comandos siguen accesibles con el mismo destino y permisos. |
| UI-3 | Pestañas y cabecera de equipo | Alternar A/B/A y revisar modalidad, autorización RDP y aislamiento de resultados. |
| UI-4 | Tabla, filtros y propiedades | Verificar búsqueda combinada, recuentos, columnas, edición y cancelación cuando existan. |
| UI-5 | Windows Update, diagnóstico y actividad | Mismos disparadores, mensajes, confirmaciones y tratamiento de errores. |
| UI-6 | Revisión de paridad y documentación | Compilación, pruebas disponibles, revisión visual y diferencias documentadas. |

Actualizar el estado de cada fase con evidencia real. Distinguir implementado, verificado, pendiente y bloqueado. Usar datos de prueba locales. Comprobar 1366 × 768 y 1920 × 1080, 100 %, 125 % y 150 %, ambos temas y teclado. No ocultar fallos previos ni declarar pruebas que no se ejecutaron.

## 7. Regla de continuidad

Antes de agregar cualquier vista futura, especificar su objeto, alcance, propiedades, acciones y resultados. Ubicarla en la estructura existente, reutilizar los recursos de tema y actualizar el mapa y las pruebas. Los módulos futuros requieren su propia autorización funcional.
